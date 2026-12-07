using AssetPass.Application.Common;
using AssetPass.Application.Features.Company.Queries.GetCompanyProfile;
using AssetPass.Application.Features.Equipment.Commands.ChangeEquipmentStatus;
using AssetPass.Application.Features.Equipment.Commands.CreateEquipment;
using AssetPass.Application.Features.Equipment.Commands.DeleteEquipment;
using AssetPass.Application.Features.Equipment.Commands.RegeneratePassport;
using AssetPass.Application.Features.Equipment.Commands.RevokePassport;
using AssetPass.Application.Features.Equipment.Commands.UpdateEquipment;
using AssetPass.Application.Features.Equipment.Commands.UploadEquipmentPhoto;
using AssetPass.Application.Features.Equipment.Queries.GetEquipment;
using AssetPass.Application.Features.Equipment.Queries.GetEquipmentById;
using AssetPass.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetPass.Api.Controllers;

/// <summary>
/// Manages equipment assets, operational statuses, and photo uploads within the authenticated tenant.
/// </summary>
[ApiController]
[Route("api/equipment")]
[Authorize]
public sealed class EquipmentController : ControllerBase
{
    private readonly GetEquipmentQueryHandler _getEquipmentHandler;
    private readonly GetEquipmentByIdQueryHandler _getEquipmentByIdHandler;
    private readonly CreateEquipmentCommandHandler _createEquipmentHandler;
    private readonly UpdateEquipmentCommandHandler _updateEquipmentHandler;
    private readonly ChangeEquipmentStatusCommandHandler _changeStatusHandler;
    private readonly UploadEquipmentPhotoCommandHandler _uploadPhotoHandler;
    private readonly DeleteEquipmentCommandHandler _deleteEquipmentHandler;
    private readonly RevokeEquipmentPassportCommandHandler _revokePassportHandler;
    private readonly RegenerateEquipmentPassportCommandHandler _regeneratePassportHandler;
    private readonly GetCompanyProfileQueryHandler _companyProfileHandler;
    private readonly IFileStorageService _fileStorage;
    private readonly IQrCodeService _qrCodeService;
    private readonly IPassportPdfService _passportPdfService;
    private readonly IConfiguration _configuration;
    private readonly ITenantContext _tenantContext;

    public EquipmentController(
        GetEquipmentQueryHandler getEquipmentHandler,
        GetEquipmentByIdQueryHandler getEquipmentByIdHandler,
        CreateEquipmentCommandHandler createEquipmentHandler,
        UpdateEquipmentCommandHandler updateEquipmentHandler,
        ChangeEquipmentStatusCommandHandler changeStatusHandler,
        UploadEquipmentPhotoCommandHandler uploadPhotoHandler,
        DeleteEquipmentCommandHandler deleteEquipmentHandler,
        RevokeEquipmentPassportCommandHandler revokePassportHandler,
        RegenerateEquipmentPassportCommandHandler regeneratePassportHandler,
        GetCompanyProfileQueryHandler companyProfileHandler,
        IFileStorageService fileStorage,
        IQrCodeService qrCodeService,
        IPassportPdfService passportPdfService,
        IConfiguration configuration,
        ITenantContext tenantContext)
    {
        _getEquipmentHandler = getEquipmentHandler;
        _getEquipmentByIdHandler = getEquipmentByIdHandler;
        _createEquipmentHandler = createEquipmentHandler;
        _updateEquipmentHandler = updateEquipmentHandler;
        _changeStatusHandler = changeStatusHandler;
        _uploadPhotoHandler = uploadPhotoHandler;
        _deleteEquipmentHandler = deleteEquipmentHandler;
        _revokePassportHandler = revokePassportHandler;
        _regeneratePassportHandler = regeneratePassportHandler;
        _companyProfileHandler = companyProfileHandler;
        _fileStorage = fileStorage;
        _qrCodeService = qrCodeService;
        _passportPdfService = passportPdfService;
        _configuration = configuration;
        _tenantContext = tenantContext;
    }

    /// <summary>
    /// Returns a paginated list of equipment with optional filters by client, establishment, category, status, or search term.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<EquipmentDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEquipment([FromQuery] GetEquipmentQuery query, CancellationToken ct)
    {
        var result = await _getEquipmentHandler.HandleAsync(query, _tenantContext.TenantId, ct);
        return Ok(ApiResponse.Ok(result));
    }

    /// <summary>
    /// Returns detailed equipment information including public passport ID and linked entities.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<EquipmentDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEquipmentById(Guid id, CancellationToken ct)
    {
        var result = await _getEquipmentByIdHandler.HandleAsync(id, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
            return NotFound(ApiResponse.Fail(result.Error!));

        return Ok(ApiResponse.Ok(result.Data!));
    }

    /// <summary>
    /// Creates a new equipment asset and generates its unique PublicId.
    /// Accessible by Owner, Administrator, Technician.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Owner,Administrator,Technician")]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateEquipment([FromBody] CreateEquipmentCommand command, CancellationToken ct)
    {
        var result = await _createEquipmentHandler.HandleAsync(command, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
        {
            if (result.Error is "Cliente no encontrado en la empresa."
                or "Categoría de equipo no encontrada o inactiva."
                or "El establecimiento especificado no pertenece al cliente o no existe.")
                return NotFound(ApiResponse.Fail(result.Error));

            return BadRequest(ApiResponse.Fail(result.Error!, result.ValidationErrors));
        }

        return StatusCode(StatusCodes.Status201Created, ApiResponse.Ok(result.Data));
    }

    /// <summary>
    /// Updates equipment specifications and assignments.
    /// Accessible by Owner, Administrator, Technician.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Owner,Administrator,Technician")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateEquipment(
        Guid id,
        [FromBody] UpdateEquipmentRequest request,
        CancellationToken ct)
    {
        var command = new UpdateEquipmentCommand
        {
            Id = id,
            ClientId = request.ClientId,
            EstablishmentId = request.EstablishmentId,
            CategoryId = request.CategoryId,
            Name = request.Name,
            Brand = request.Brand,
            Model = request.Model,
            SerialNumber = request.SerialNumber,
            Description = request.Description,
            Status = request.Status,
            InstallationDate = request.InstallationDate,
            AcquisitionDate = request.AcquisitionDate
        };

        var result = await _updateEquipmentHandler.HandleAsync(command, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
        {
            if (result.Error is "Equipo no encontrado."
                or "El cliente especificado no existe en la empresa."
                or "Categoría de equipo no encontrada o inactiva."
                or "El establecimiento especificado no pertenece al cliente o no existe.")
                return NotFound(ApiResponse.Fail(result.Error));

            return BadRequest(ApiResponse.Fail(result.Error!, result.ValidationErrors));
        }

        return Ok(ApiResponse.Ok("Equipo actualizado exitosamente."));
    }

    /// <summary>
    /// Updates only the operational status of an equipment asset (Active, InMaintenance, OutOfService, Retired).
    /// Accessible by Owner, Administrator, Technician.
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Owner,Administrator,Technician")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] ChangeEquipmentStatusRequest request,
        CancellationToken ct)
    {
        var result = await _changeStatusHandler.HandleAsync(id, request.Status, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
        {
            if (result.Error == "Equipo no encontrado.")
                return NotFound(ApiResponse.Fail(result.Error));

            return BadRequest(ApiResponse.Fail(result.Error!));
        }

        return Ok(ApiResponse.Ok("Estado del equipo actualizado exitosamente."));
    }

    /// <summary>
    /// Uploads or replaces an equipment photo (JPG, PNG, WebP, max 5 MB).
    /// Accessible by Owner, Administrator, Technician.
    /// </summary>
    [HttpPost("{id:guid}/photo")]
    [Authorize(Roles = "Owner,Administrator,Technician")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadPhoto(Guid id, IFormFile? file, CancellationToken ct)
    {
        if (file is null)
            return BadRequest(ApiResponse.Fail("Debe adjuntar una imagen."));

        await using var stream = file.OpenReadStream();
        var command = new UploadEquipmentPhotoCommand
        {
            EquipmentId = id,
            FileStream = stream,
            FileName = file.FileName,
            ContentType = file.ContentType,
            FileSizeBytes = file.Length
        };

        var result = await _uploadPhotoHandler.HandleAsync(command, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
        {
            if (result.Error == "Equipo no encontrado.")
                return NotFound(ApiResponse.Fail(result.Error));

            return BadRequest(ApiResponse.Fail(result.Error!));
        }

        return Ok(ApiResponse.Ok(result.Data!));
    }

    /// <summary>
    /// Streams the equipment photo if present.
    /// </summary>
    [HttpGet("{id:guid}/photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPhoto(Guid id, CancellationToken ct)
    {
        var equipment = await _getEquipmentByIdHandler.HandleAsync(id, _tenantContext.TenantId, ct);
        if (!equipment.IsSuccess || string.IsNullOrWhiteSpace(equipment.Data?.PhotoPath))
            return NotFound();

        var stream = await _fileStorage.GetFileAsync(equipment.Data.PhotoPath, ct);
        if (stream is null)
            return NotFound();

        var ext = Path.GetExtension(equipment.Data.PhotoPath).ToLowerInvariant();
        var contentType = ext switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };

        return File(stream, contentType);
    }

    /// <summary>
    /// Generates and downloads the equipment QR code as PNG.
    /// </summary>
    [HttpGet("{id:guid}/qr")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetQrCode(Guid id, CancellationToken ct)
    {
        var result = await _getEquipmentByIdHandler.HandleAsync(id, _tenantContext.TenantId, ct);
        if (!result.IsSuccess || result.Data is null)
            return NotFound(ApiResponse.Fail("Equipo no encontrado."));

        var baseUrl = (_configuration["AppSettings:PublicBaseUrl"] ?? $"{Request.Scheme}://{Request.Host}").TrimEnd('/');
        var passportUrl = $"{baseUrl}/p/{result.Data.PublicId}";
        var pngBytes = _qrCodeService.GenerateQrCode(passportUrl, 12);

        return File(pngBytes, "image/png", $"qr-{result.Data.PublicId}.png");
    }

    /// <summary>
    /// Generates a printable PDF label containing the equipment details and QR code.
    /// </summary>
    [HttpGet("{id:guid}/passport-pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPassportPdf(Guid id, CancellationToken ct)
    {
        var result = await _getEquipmentByIdHandler.HandleAsync(id, _tenantContext.TenantId, ct);
        if (!result.IsSuccess || result.Data is null)
            return NotFound(ApiResponse.Fail("Equipo no encontrado."));

        var companyResult = await _companyProfileHandler.HandleAsync(_tenantContext.TenantId, ct);
        var companyName = companyResult.IsSuccess && companyResult.Data is not null
            ? companyResult.Data.CommercialName
            : "AssetPass";

        var baseUrl = (_configuration["AppSettings:PublicBaseUrl"] ?? $"{Request.Scheme}://{Request.Host}").TrimEnd('/');
        var passportUrl = $"{baseUrl}/p/{result.Data.PublicId}";
        var qrBytes = _qrCodeService.GenerateQrCode(passportUrl, 10);

        var pdfBytes = _passportPdfService.GenerateLabelPdf(new PassportLabelData
        {
            CompanyName = companyName,
            EquipmentName = result.Data.Name,
            CategoryName = result.Data.CategoryName,
            Brand = result.Data.Brand,
            Model = result.Data.Model,
            SerialNumber = result.Data.SerialNumber,
            PublicId = result.Data.PublicId,
            QrCodePng = qrBytes
        });

        return File(pdfBytes, "application/pdf", $"pasaporte-{result.Data.PublicId}.pdf");
    }

    /// <summary>
    /// Revokes the active public QR link without deleting the equipment.
    /// Accessible by Owner, Administrator.
    /// </summary>
    [HttpPost("{id:guid}/passport/revoke")]
    [Authorize(Roles = "Owner,Administrator")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevokePassport(Guid id, CancellationToken ct)
    {
        var result = await _revokePassportHandler.HandleAsync(id, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
            return NotFound(ApiResponse.Fail(result.Error!));

        return Ok(ApiResponse.Ok("Pasaporte digital revocado exitosamente."));
    }

    /// <summary>
    /// Regenerates a new PublicId and reactivates the public QR link.
    /// Accessible by Owner, Administrator.
    /// </summary>
    [HttpPost("{id:guid}/passport/regenerate")]
    [Authorize(Roles = "Owner,Administrator")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RegeneratePassport(Guid id, CancellationToken ct)
    {
        var result = await _regeneratePassportHandler.HandleAsync(id, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
            return NotFound(ApiResponse.Fail(result.Error!));

        return Ok(ApiResponse.Ok(result.Data!));
    }

    /// <summary>
    /// Soft deletes an equipment asset (marks status as Retired and deactivates its public passport link).
    /// Accessible by Owner, Administrator.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Owner,Administrator")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEquipment(Guid id, CancellationToken ct)
    {
        var result = await _deleteEquipmentHandler.HandleAsync(id, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
            return NotFound(ApiResponse.Fail(result.Error!));

        return Ok(ApiResponse.Ok("Equipo retirado exitosamente."));
    }
}
