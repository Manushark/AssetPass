using AssetPass.Application.Common;
using AssetPass.Application.Features.PublicPortal.Queries.GetPublicEquipmentPassport;
using AssetPass.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Api.Controllers;

/// <summary>
/// Public mobile-first equipment passport endpoints.
/// Protected by IP rate limiting (*:/api/public/*) and strict data exposure protection.
/// </summary>
[ApiController]
[Route("api/public/equipment")]
[AllowAnonymous]
public sealed class PublicPortalController : ControllerBase
{
    private readonly GetPublicEquipmentPassportQueryHandler _getPassportHandler;
    private readonly IApplicationDbContext _db;
    private readonly IFileStorageService _fileStorage;

    public PublicPortalController(
        GetPublicEquipmentPassportQueryHandler getPassportHandler,
        IApplicationDbContext db,
        IFileStorageService fileStorage)
    {
        _getPassportHandler = getPassportHandler;
        _db = db;
        _fileStorage = fileStorage;
    }

    /// <summary>
    /// Returns public equipment passport details by PublicId, respecting tenant visibility flags and revocation state.
    /// </summary>
    [HttpGet("{publicId}")]
    [ProducesResponseType(typeof(ApiResponse<PublicEquipmentPassportDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPublicPassport(string publicId, CancellationToken ct)
    {
        var result = await _getPassportHandler.HandleAsync(publicId, ct);
        if (!result.IsSuccess)
            return NotFound(ApiResponse.Fail(result.Error!));

        return Ok(ApiResponse.Ok(result.Data!));
    }

    /// <summary>
    /// Streams the equipment photo on the public portal ONLY if the passport is active and tenant allows photo visibility.
    /// </summary>
    [HttpGet("{publicId}/photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPublicPhoto(string publicId, CancellationToken ct)
    {
        var equipment = await _db.Equipment
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.PublicId == publicId.Trim(), ct);

        if (equipment is null || !equipment.IsPublicLinkActive || string.IsNullOrWhiteSpace(equipment.PhotoPath))
            return NotFound();

        var tenant = await _db.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == equipment.TenantId && t.IsActive, ct);

        if (tenant is null || !tenant.ShowEquipmentPhotoInPublicPortal)
            return NotFound();

        var stream = await _fileStorage.GetFileAsync(equipment.PhotoPath, ct);
        if (stream is null)
            return NotFound();

        var ext = Path.GetExtension(equipment.PhotoPath).ToLowerInvariant();
        var contentType = ext switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };

        return File(stream, contentType);
    }
}
