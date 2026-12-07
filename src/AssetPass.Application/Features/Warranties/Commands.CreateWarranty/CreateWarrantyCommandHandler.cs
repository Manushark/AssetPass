using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Warranties.Commands.CreateWarranty;

public sealed class CreateWarrantyCommand
{
    public Guid EquipmentId { get; init; }
    public string Provider { get; init; } = string.Empty;
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public string? Conditions { get; init; }
    public string? Notes { get; init; }
}

public sealed class CreateWarrantyCommandHandler
{
    private readonly IApplicationDbContext _db;

    public CreateWarrantyCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<Guid>> HandleAsync(
        CreateWarrantyCommand command,
        Guid tenantId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.Provider))
            return Result<Guid>.Failure("El proveedor de la garantía es obligatorio.");

        if (command.EndDate <= command.StartDate)
            return Result<Guid>.Failure("La fecha de vencimiento debe ser posterior a la fecha de inicio.");

        var equipmentExists = await _db.Equipment
            .AnyAsync(e => e.Id == command.EquipmentId && e.TenantId == tenantId, ct);
        if (!equipmentExists)
            return Result<Guid>.NotFound("Equipo no encontrado en la empresa.");

        var now = DateTime.UtcNow;
        var status = command.EndDate <= now
            ? WarrantyStatus.Expired
            : (command.EndDate <= now.AddDays(30) ? WarrantyStatus.ExpiringSoon : WarrantyStatus.Active);

        var warranty = new Warranty
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            EquipmentId = command.EquipmentId,
            Provider = command.Provider.Trim(),
            StartDate = command.StartDate,
            EndDate = command.EndDate,
            Conditions = command.Conditions?.Trim(),
            Notes = command.Notes?.Trim(),
            Status = status,
            CreatedAt = now
        };

        _db.Warranties.Add(warranty);
        await _db.SaveChangesAsync(ct);

        return Result<Guid>.Success(warranty.Id);
    }
}
