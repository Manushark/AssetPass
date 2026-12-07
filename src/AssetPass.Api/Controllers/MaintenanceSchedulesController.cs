using AssetPass.Application.Common;
using AssetPass.Application.Features.MaintenanceSchedules.Commands.CreateMaintenanceSchedule;
using AssetPass.Application.Features.MaintenanceSchedules.Queries.GetMaintenanceSchedules;
using AssetPass.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetPass.Api.Controllers;

[ApiController]
[Route("api/maintenance-schedules")]
[Authorize]
public sealed class MaintenanceSchedulesController : ControllerBase
{
    private readonly GetMaintenanceSchedulesQueryHandler _getHandler;
    private readonly CreateMaintenanceScheduleCommandHandler _createHandler;
    private readonly ITenantContext _tenantContext;

    public MaintenanceSchedulesController(
        GetMaintenanceSchedulesQueryHandler getHandler,
        CreateMaintenanceScheduleCommandHandler createHandler,
        ITenantContext tenantContext)
    {
        _getHandler = getHandler;
        _createHandler = createHandler;
        _tenantContext = tenantContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<MaintenanceScheduleDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSchedules([FromQuery] GetMaintenanceSchedulesQuery query, CancellationToken ct)
    {
        var result = await _getHandler.HandleAsync(query, _tenantContext.TenantId, ct);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Administrator,Technician")]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateSchedule([FromBody] CreateMaintenanceScheduleCommand command, CancellationToken ct)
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
