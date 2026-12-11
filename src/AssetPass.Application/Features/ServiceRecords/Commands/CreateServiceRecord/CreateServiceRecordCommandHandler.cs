using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.ServiceRecords.Commands.CreateServiceRecord;

public sealed class CreateServiceRecordCommand
{
    public Guid EquipmentId { get; init; }
    public Guid? TechnicianId { get; init; }
    public ServiceType ServiceType { get; init; } = ServiceType.Maintenance;
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Observations { get; init; }
    public DateTime? ServiceDate { get; init; }
    public int? DurationMinutes { get; init; }
    public DateTime? NextServiceDate { get; init; }
    public bool IsPublic { get; init; } = true;
    public string? PrivateNotes { get; init; }
}

public sealed class CreateServiceRecordCommandHandler
{
    private readonly IApplicationDbContext _db;

    public CreateServiceRecordCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<Guid>> HandleAsync(
        CreateServiceRecordCommand command,
        Guid tenantId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.Title))
            return Result<Guid>.Failure("El título de la intervención es obligatorio.");

        var equipmentExists = await _db.Equipment
            .AnyAsync(e => e.Id == command.EquipmentId && e.TenantId == tenantId, ct);
        if (!equipmentExists)
            return Result<Guid>.NotFound("Equipo no encontrado en la empresa.");

        var record = new ServiceRecord
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            EquipmentId = command.EquipmentId,
            TechnicianId = command.TechnicianId,
            ServiceType = command.ServiceType,
            Title = command.Title.Trim(),
            Description = command.Description?.Trim(),
            Observations = command.Observations?.Trim(),
            ServiceDate = command.ServiceDate ?? DateTime.UtcNow,
            DurationMinutes = command.DurationMinutes,
            NextServiceDate = command.NextServiceDate,
            IsPublic = command.IsPublic,
            PrivateNotes = command.PrivateNotes?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _db.ServiceRecords.Add(record);
        await _db.SaveChangesAsync(ct);

        return Result<Guid>.Success(record.Id);
    }
}
