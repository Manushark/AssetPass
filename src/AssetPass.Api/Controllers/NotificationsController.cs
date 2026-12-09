using AssetPass.Application.Common;
using AssetPass.Application.Features.Notifications.Commands.MarkNotificationRead;
using AssetPass.Application.Features.Notifications.Queries.GetNotifications;
using AssetPass.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetPass.Api.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public sealed class NotificationsController : ControllerBase
{
    private readonly GetNotificationsQueryHandler _getHandler;
    private readonly MarkNotificationReadCommandHandler _markReadHandler;
    private readonly INotificationDispatcherService _dispatcher;
    private readonly ITenantContext _tenantContext;

    public NotificationsController(
        GetNotificationsQueryHandler getHandler,
        MarkNotificationReadCommandHandler markReadHandler,
        INotificationDispatcherService dispatcher,
        ITenantContext tenantContext)
    {
        _getHandler = getHandler;
        _markReadHandler = markReadHandler;
        _dispatcher = dispatcher;
        _tenantContext = tenantContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<NotificationDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNotifications([FromQuery] GetNotificationsQuery query, CancellationToken ct)
    {
        var result = await _getHandler.HandleAsync(query, _tenantContext.TenantId, ct);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpPatch("{id:guid}/read")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken ct)
    {
        var result = await _markReadHandler.HandleAsync(id, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
            return NotFound(ApiResponse.Fail(result.Error!));
        return Ok(ApiResponse.Ok("Notificación marcada como leída."));
    }

    [HttpPost("read-all")]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkAllRead(CancellationToken ct)
    {
        var result = await _markReadHandler.MarkAllReadAsync(_tenantContext.TenantId, ct);
        return Ok(ApiResponse.Ok(result.Data));
    }

    [HttpPost("dispatch")]
    [Authorize(Roles = "Owner,Administrator")]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    public async Task<IActionResult> DispatchAlerts(CancellationToken ct)
    {
        var created = await _dispatcher.DispatchTenantAlertsAsync(_tenantContext.TenantId, ct);
        return Ok(ApiResponse.Ok(created));
    }
}
