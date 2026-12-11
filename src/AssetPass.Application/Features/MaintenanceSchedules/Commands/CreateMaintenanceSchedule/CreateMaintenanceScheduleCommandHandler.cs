using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.MaintenanceSchedules.Commands.CreateMaintenanceSchedule;

public sealed class CreateMaintenanceScheduleCommand
{
    public Guid EquipmentId { get; init; }
    public int FrequencyDays { get; init; } = 90;
    public DateTime? NextMaintenanceDate { get; init; }
    public Guid? AssignedTechnicianId { get; init; }
    public string? Description { get; init; }
}

public sealed class CreateMaintenanceScheduleCommandHandler
{
    private readonly IApplicationDbContext _db;

    public CreateMaintenanceScheduleCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<Guid>> HandleAsync(
        CreateMaintenanceScheduleCommand command,
        Guid tenantId,
        CancellationToken ct = default)
    {
        if (command.FrequencyDays <= 0)
            return Result<Guid>.Failure("La frecuencia de mantenimiento debe ser mayor a 0 días.");

        var equipmentExists = await _db.Equipment
            .AnyAsync(e => e.Id == command.EquipmentId && e.TenantId == tenantId, ct);
        if (!equipmentExists)
            return Result<Guid>.NotFound("Equipo no encontrado en la empresa.");

        var schedule = new MaintenanceSchedule
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            EquipmentId = command.EquipmentId,
            FrequencyDays = command.FrequencyDays,
            NextMaintenanceDate = command.NextMaintenanceDate ?? DateTime.UtcNow.AddDays(command.FrequencyDays),
            AssignedTechnicianId = command.AssignedTechnicianId,
            Description = command.Description?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.MaintenanceSchedules.Add(schedule);
        await _db.SaveChangesAsync(ct);

        return Result<Guid>.Success(schedule.Id);
    }
}
