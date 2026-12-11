using AssetPass.Application.Common;
using AssetPass.Application.Features.Dashboard.Queries.GetDashboardMetrics;
using AssetPass.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetPass.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public sealed class DashboardController : ControllerBase
{
    private readonly GetDashboardMetricsQueryHandler _getMetricsHandler;
    private readonly ITenantContext _tenantContext;

    public DashboardController(
        GetDashboardMetricsQueryHandler getMetricsHandler,
        ITenantContext tenantContext)
    {
        _getMetricsHandler = getMetricsHandler;
        _tenantContext = tenantContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<DashboardMetricsDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMetrics(CancellationToken ct)
    {
        var result = await _getMetricsHandler.HandleAsync(_tenantContext.TenantId, ct);
        return Ok(ApiResponse.Ok(result.Data!));
    }
}
