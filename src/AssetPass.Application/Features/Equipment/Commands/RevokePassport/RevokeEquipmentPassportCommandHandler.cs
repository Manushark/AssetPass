using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Equipment.Commands.RevokePassport;

public sealed class RevokeEquipmentPassportCommandHandler
{
    private readonly IApplicationDbContext _db;

    public RevokeEquipmentPassportCommandHandler(IApplicationDbContext db)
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

        equipment.IsPublicLinkActive = false;
        equipment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
