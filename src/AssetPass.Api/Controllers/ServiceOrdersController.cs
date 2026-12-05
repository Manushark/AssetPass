using System.Security.Claims;
using AssetPass.Application.Common;
using AssetPass.Application.Features.ServiceOrders.Commands.ChangeServiceOrderStatus;
using AssetPass.Application.Features.ServiceOrders.Commands.CreateServiceOrder;
using AssetPass.Application.Features.ServiceOrders.Commands.UploadAttachment;
using AssetPass.Application.Features.ServiceOrders.Queries.GetServiceOrders;
using AssetPass.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetPass.Api.Controllers;

[ApiController]
[Route("api/service-orders")]
[Authorize]
public sealed class ServiceOrdersController : ControllerBase
{
    private readonly GetServiceOrdersQueryHandler _getOrdersHandler;
    private readonly CreateServiceOrderCommandHandler _createOrderHandler;
    private readonly ChangeServiceOrderStatusCommandHandler _changeStatusHandler;
    private readonly UploadServiceOrderAttachmentCommandHandler _uploadAttachmentHandler;
    private readonly ITenantContext _tenantContext;

    public ServiceOrdersController(
        GetServiceOrdersQueryHandler getOrdersHandler,
        CreateServiceOrderCommandHandler createOrderHandler,
        ChangeServiceOrderStatusCommandHandler changeStatusHandler,
        UploadServiceOrderAttachmentCommandHandler uploadAttachmentHandler,
        ITenantContext tenantContext)
    {
        _getOrdersHandler = getOrdersHandler;
        _createOrderHandler = createOrderHandler;
        _changeStatusHandler = changeStatusHandler;
        _uploadAttachmentHandler = uploadAttachmentHandler;
        _tenantContext = tenantContext;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<ServiceOrderDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetServiceOrders([FromQuery] GetServiceOrdersQuery query, CancellationToken ct)
    {
        var result = await _getOrdersHandler.HandleAsync(query, _tenantContext.TenantId, ct);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Administrator,Technician")]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateServiceOrder([FromBody] CreateServiceOrderCommand command, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userEmail = User.FindFirstValue(ClaimTypes.Email);
        var result = await _createOrderHandler.HandleAsync(command, _tenantContext.TenantId, userId, userEmail, ct);

        if (!result.IsSuccess)
        {
            if (result.Error == "Equipo no encontrado en la empresa.")
                return NotFound(ApiResponse.Fail(result.Error));
            return BadRequest(ApiResponse.Fail(result.Error!, result.ValidationErrors));
        }

        return StatusCode(StatusCodes.Status201Created, ApiResponse.Ok(result.Data));
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Owner,Administrator,Technician")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] ChangeServiceOrderStatusRequest request,
        CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userEmail = User.FindFirstValue(ClaimTypes.Email);
        var result = await _changeStatusHandler.HandleAsync(id, request, _tenantContext.TenantId, userId, userEmail, ct);

        if (!result.IsSuccess)
        {
            if (result.Error == "Orden de servicio no encontrada.")
                return NotFound(ApiResponse.Fail(result.Error));
            return BadRequest(ApiResponse.Fail(result.Error!));
        }

        return Ok(ApiResponse.Ok("Estado de orden actualizado exitosamente."));
    }

    [HttpPost("{id:guid}/attachments")]
    [Authorize(Roles = "Owner,Administrator,Technician")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
    public async Task<IActionResult> UploadAttachment(Guid id, IFormFile? file, CancellationToken ct)
    {
        if (file is null)
            return BadRequest(ApiResponse.Fail("Debe adjuntar un archivo."));

        await using var stream = file.OpenReadStream();
        var command = new UploadServiceOrderAttachmentCommand
        {
            ServiceOrderId = id,
            FileStream = stream,
            FileName = file.FileName,
            ContentType = file.ContentType,
            FileSizeBytes = file.Length
        };

        var result = await _uploadAttachmentHandler.HandleAsync(command, _tenantContext.TenantId, ct);
        if (!result.IsSuccess)
        {
            if (result.Error == "Orden de servicio no encontrada.")
                return NotFound(ApiResponse.Fail(result.Error));
            return BadRequest(ApiResponse.Fail(result.Error!));
        }

        return StatusCode(StatusCodes.Status201Created, ApiResponse.Ok(result.Data));
    }
}
