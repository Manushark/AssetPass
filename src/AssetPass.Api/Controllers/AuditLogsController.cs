using AssetPass.Application.Common;
using AssetPass.Application.Features.AuditLogs.Queries.GetAuditLogs;
using AssetPass.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetPass.Api.Controllers;

[ApiController]
[Route("api/audit-logs")]
[Authorize(Roles = "Owner,Administrator")]
public sealed class AuditLogsController : ControllerBase
{
    private readonly GetAuditLogsQueryHandler _getAuditLogsHandler;
    private readonly ITenantContext _tenantContext;

    public AuditLogsController(
        GetAuditLogsQueryHandler getAuditLogsHandler,
        ITenantContext tenantContext)
    {
        _getAuditLogsHandler = getAuditLogsHandler;
        _tenantContext = tenantContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<AuditLogDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAuditLogs([FromQuery] GetAuditLogsQuery query, CancellationToken ct)
    {
        var result = await _getAuditLogsHandler.HandleAsync(query, _tenantContext.TenantId, ct);
        return Ok(ApiResponse.Ok(result));
    }
}
