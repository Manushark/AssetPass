using AssetPass.Application.Common;
using AssetPass.Application.Features.Warranties.Commands.CreateWarranty;
using AssetPass.Application.Features.Warranties.Queries.GetWarranties;
using AssetPass.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetPass.Api.Controllers;

[ApiController]
[Route("api/warranties")]
[Authorize]
public sealed class WarrantiesController : ControllerBase
{
    private readonly GetWarrantiesQueryHandler _getHandler;
    private readonly CreateWarrantyCommandHandler _createHandler;
    private readonly ITenantContext _tenantContext;

    public WarrantiesController(
        GetWarrantiesQueryHandler getHandler,
        CreateWarrantyCommandHandler createHandler,
        ITenantContext tenantContext)
    {
        _getHandler = getHandler;
        _createHandler = createHandler;
        _tenantContext = tenantContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<WarrantyDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWarranties([FromQuery] GetWarrantiesQuery query, CancellationToken ct)
    {
        var result = await _getHandler.HandleAsync(query, _tenantContext.TenantId, ct);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Administrator,Technician")]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateWarranty([FromBody] CreateWarrantyCommand command, CancellationToken ct)
    {
        var result = await _createHandler.HandleAsync(command, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
        {
            if (result.Error == "Equipo no encontrado en la empresa.")
                return NotFound(ApiResponse.Fail(result.Error));
            return BadRequest(ApiResponse.Fail(result.Error!));
        }

        return StatusCode(StatusCodes.Status201Created, ApiResponse.Ok(result.Data));
    }
}
