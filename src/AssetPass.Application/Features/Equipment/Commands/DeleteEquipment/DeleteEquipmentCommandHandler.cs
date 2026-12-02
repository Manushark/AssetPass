using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Equipment.Commands.DeleteEquipment;

public sealed class DeleteEquipmentCommandHandler
{
    private readonly IApplicationDbContext _db;

    public DeleteEquipmentCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result> HandleAsync(
        Guid equipmentId,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var equipment = await _db.Equipment
            .FirstOrDefaultAsync(e => e.Id == equipmentId && e.TenantId == tenantId, ct);

        if (equipment is null)
            return Result.NotFound("Equipo no encontrado.");

        // Soft delete: mark as Retired and deactivate public link
        equipment.Status = EquipmentStatus.Retired;
        equipment.IsPublicLinkActive = false;
        equipment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
