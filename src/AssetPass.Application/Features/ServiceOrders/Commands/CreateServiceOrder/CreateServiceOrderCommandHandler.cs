using System.Text.Json;
using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using AssetPass.Domain.Enums;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.ServiceOrders.Commands.CreateServiceOrder;

public sealed class CreateServiceOrderCommandHandler
{
    private readonly IApplicationDbContext _db;
    private readonly IValidator<CreateServiceOrderCommand> _validator;

    public CreateServiceOrderCommandHandler(
        IApplicationDbContext db,
        IValidator<CreateServiceOrderCommand> validator)
    {
        _db = db;
        _validator = validator;
    }

    public async Task<Result<Guid>> HandleAsync(
        CreateServiceOrderCommand command,
        Guid tenantId,
        string? userId = null,
        string? userEmail = null,
        CancellationToken ct = default)
    {
        var valResult = await _validator.ValidateAsync(command, ct);
        if (!valResult.IsValid)
            return Result<Guid>.Failure(valResult.Errors.Select(e => e.ErrorMessage).ToArray());

        if (!string.IsNullOrWhiteSpace(command.IdempotencyKey))
        {
            var existing = await _db.ServiceOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.TenantId == tenantId && o.IdempotencyKey == command.IdempotencyKey, ct);
            if (existing is not null)
                return Result<Guid>.Success(existing.Id);
        }

        var equipment = await _db.Equipment
            .FirstOrDefaultAsync(e => e.Id == command.EquipmentId && e.TenantId == tenantId, ct);
        if (equipment is null)
            return Result<Guid>.NotFound("Equipo no encontrado en la empresa.");

        var orderNumber = $"SO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var order = new ServiceOrder
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            OrderNumber = orderNumber,
            EquipmentId = equipment.Id,
            ClientId = equipment.ClientId,
            EstablishmentId = equipment.EstablishmentId,
            AssignedTechnicianId = command.AssignedTechnicianId,
            ServiceType = command.ServiceType,
            Title = command.Title.Trim(),
            Description = command.Description?.Trim(),
            Status = command.ScheduledDate.HasValue ? ServiceOrderStatus.Scheduled : ServiceOrderStatus.Pending,
            ScheduledDate = command.ScheduledDate,
            Priority = command.Priority,
            IdempotencyKey = command.IdempotencyKey,
            CreatedAt = DateTime.UtcNow
        };

        _db.ServiceOrders.Add(order);
        _db.AuditLogs.Add(new AuditLog
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            EntityType = nameof(ServiceOrder),
            EntityId = order.Id,
            Action = "Created",
            NewValues = JsonSerializer.Serialize(new { order.OrderNumber, order.Title, Status = order.Status.ToString() }),
            UserId = userId,
            UserEmail = userEmail,
            Timestamp = DateTime.UtcNow
        });

        await _db.SaveChangesAsync(ct);

        return Result<Guid>.Success(order.Id);
    }
}
