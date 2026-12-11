using AssetPass.Application.Common;
using AssetPass.Application.Features.Subscriptions;
using AssetPass.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetPass.Api.Controllers;

[ApiController]
[Route("api/subscriptions")]
[Authorize]
public sealed class SubscriptionsController : ControllerBase
{
    private readonly SubscriptionServiceHandler _handler;
    private readonly ITenantContext _tenantContext;

    public SubscriptionsController(
        SubscriptionServiceHandler handler,
        ITenantContext tenantContext)
    {
        _handler = handler;
        _tenantContext = tenantContext;
    }

    [HttpGet("plans")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<PlanDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPlans(CancellationToken ct)
    {
        var plans = await _handler.GetPlansAsync(ct);
        return Ok(ApiResponse.Ok(plans));
    }

    [HttpGet("current")]
    [ProducesResponseType(typeof(ApiResponse<CurrentSubscriptionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurrent(CancellationToken ct)
    {
        var result = await _handler.GetCurrentAsync(_tenantContext.TenantId, ct);
        if (!result.IsSuccess)
            return NotFound(ApiResponse.Fail(result.Error!));
        return Ok(ApiResponse.Ok(result.Data!));
    }

    [HttpPost("change-plan")]
    [Authorize(Roles = "Owner,Administrator")]
    [ProducesResponseType(typeof(ApiResponse<CheckoutSessionResult>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangePlan([FromBody] ChangePlanRequest request, CancellationToken ct)
    {
        var result = await _handler.ChangePlanAsync(_tenantContext.TenantId, request.PlanId, ct);
        if (!result.IsSuccess)
            return BadRequest(ApiResponse.Fail(result.Error!));
        return Ok(ApiResponse.Ok(result.Data!));
    }

    [HttpPost("cancel")]
    [Authorize(Roles = "Owner")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Cancel(CancellationToken ct)
    {
        var result = await _handler.CancelAsync(_tenantContext.TenantId, ct);
        if (!result.IsSuccess)
            return NotFound(ApiResponse.Fail(result.Error!));
        return Ok(ApiResponse.Ok("Suscripción cancelada."));
    }
}
