using System.Text.Json;
using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.ServiceOrders.Commands.ChangeServiceOrderStatus;

public sealed class ChangeServiceOrderStatusRequest
{
    public ServiceOrderStatus Status { get; init; }
    public string? Observations { get; init; }
    public string? MaterialsUsed { get; init; }
    public string? Result { get; init; }
    public int? DurationMinutes { get; init; }
    public bool IsPublicRecord { get; init; } = true;
}

public sealed class ChangeServiceOrderStatusCommandHandler
{
    private readonly IApplicationDbContext _db;

    public ChangeServiceOrderStatusCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result> HandleAsync(
        Guid orderId,
        ChangeServiceOrderStatusRequest request,
        Guid tenantId,
        string? userId = null,
        string? userEmail = null,
        CancellationToken ct = default)
    {
        if (!Enum.IsDefined(request.Status))
            return Result.Failure("Estado de orden de servicio no válido.");

        var order = await _db.ServiceOrders
            .FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == tenantId, ct);

        if (order is null)
            return Result.NotFound("Orden de servicio no encontrada.");

        if (order.Status == ServiceOrderStatus.Completed || order.Status == ServiceOrderStatus.Cancelled)
            return Result.Failure("No se puede cambiar el estado de una orden completada o cancelada.");

        var oldStatus = order.Status;
        order.Status = request.Status;
        order.Observations = request.Observations?.Trim() ?? order.Observations;
        order.MaterialsUsed = request.MaterialsUsed?.Trim() ?? order.MaterialsUsed;
        order.Result = request.Result?.Trim() ?? order.Result;
        order.UpdatedAt = DateTime.UtcNow;

        if (request.Status == ServiceOrderStatus.Completed)
        {
            var now = DateTime.UtcNow;
            order.CompletedDate = now;

            // Automatically create an immutable ServiceRecord in equipment history
            var record = new ServiceRecord
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                EquipmentId = order.EquipmentId,
                ServiceOrderId = order.Id,
                TechnicianId = order.AssignedTechnicianId,
                ServiceType = order.ServiceType,
                Title = order.Title,
                Description = order.Description,
                Observations = order.Observations,
                ServiceDate = now,
                DurationMinutes = request.DurationMinutes,
                IsPublic = request.IsPublicRecord,
                CreatedAt = now
            };
            _db.ServiceRecords.Add(record);

            // Update active maintenance schedule if this was preventive maintenance
            if (order.ServiceType == ServiceType.Maintenance)
            {
                var schedule = await _db.MaintenanceSchedules
                    .FirstOrDefaultAsync(m => m.EquipmentId == order.EquipmentId && m.TenantId == tenantId && m.IsActive, ct);
                if (schedule is not null)
                {
                    schedule.LastMaintenanceDate = now;
                    schedule.NextMaintenanceDate = now.AddDays(schedule.FrequencyDays);
                    schedule.UpdatedAt = now;
                }
            }
        }

        _db.AuditLogs.Add(new AuditLog
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            EntityType = nameof(ServiceOrder),
            EntityId = order.Id,
            Action = "StatusChanged",
            OldValues = JsonSerializer.Serialize(new { Status = oldStatus.ToString() }),
            NewValues = JsonSerializer.Serialize(new { Status = order.Status.ToString() }),
            UserId = userId,
            UserEmail = userEmail,
            Timestamp = DateTime.UtcNow
        });

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
