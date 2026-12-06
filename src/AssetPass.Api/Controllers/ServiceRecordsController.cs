using AssetPass.Application.Common;
using AssetPass.Application.Features.ServiceRecords.Commands.CreateServiceRecord;
using AssetPass.Application.Features.ServiceRecords.Queries.GetServiceRecords;
using AssetPass.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetPass.Api.Controllers;

[ApiController]
[Route("api/service-records")]
[Authorize]
public sealed class ServiceRecordsController : ControllerBase
{
    private readonly GetServiceRecordsQueryHandler _getRecordsHandler;
    private readonly CreateServiceRecordCommandHandler _createRecordHandler;
    private readonly ITenantContext _tenantContext;

    public ServiceRecordsController(
        GetServiceRecordsQueryHandler getRecordsHandler,
        CreateServiceRecordCommandHandler createRecordHandler,
        ITenantContext tenantContext)
    {
        _getRecordsHandler = getRecordsHandler;
        _createRecordHandler = createRecordHandler;
        _tenantContext = tenantContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<ServiceRecordDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetServiceRecords([FromQuery] GetServiceRecordsQuery query, CancellationToken ct)
    {
        var result = await _getRecordsHandler.HandleAsync(query, _tenantContext.TenantId, ct);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Administrator,Technician")]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateServiceRecord([FromBody] CreateServiceRecordCommand command, CancellationToken ct)
    {
        var result = await _createRecordHandler.HandleAsync(command, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
        {
            if (result.Error == "Equipo no encontrado en la empresa.")
                return NotFound(ApiResponse.Fail(result.Error));
            return BadRequest(ApiResponse.Fail(result.Error!));
        }

        return StatusCode(StatusCodes.Status201Created, ApiResponse.Ok(result.Data));
    }
}
