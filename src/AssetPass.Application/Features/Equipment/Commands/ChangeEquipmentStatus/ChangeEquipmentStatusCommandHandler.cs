using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Equipment.Commands.ChangeEquipmentStatus;

public sealed class ChangeEquipmentStatusRequest
{
    public EquipmentStatus Status { get; init; }
}

public sealed class ChangeEquipmentStatusCommandHandler
{
    private readonly IApplicationDbContext _db;

    public ChangeEquipmentStatusCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result> HandleAsync(
        Guid equipmentId,
        EquipmentStatus newStatus,
        Guid tenantId,
        CancellationToken ct = default)
    {
        if (!Enum.IsDefined(newStatus))
            return Result.Failure("El estado del equipo no es válido.");

        var equipment = await _db.Equipment
            .FirstOrDefaultAsync(e => e.Id == equipmentId && e.TenantId == tenantId, ct);

        if (equipment is null)
            return Result.NotFound("Equipo no encontrado.");

        equipment.Status = newStatus;
        equipment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
