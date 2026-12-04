using System.Security.Cryptography;
using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Equipment.Commands.RegeneratePassport;

public sealed class RegenerateEquipmentPassportCommandHandler
{
    private const string PublicIdAlphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz_-";
    private const int PublicIdLength = 21;

    private readonly IApplicationDbContext _db;

    public RegenerateEquipmentPassportCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<string>> HandleAsync(
        Guid equipmentId,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var equipment = await _db.Equipment
            .FirstOrDefaultAsync(e => e.Id == equipmentId && e.TenantId == tenantId, ct);

        if (equipment is null)
            return Result<string>.NotFound("Equipo no encontrado.");

        var newPublicId = await GenerateUniquePublicIdAsync(ct);
        equipment.PublicId = newPublicId;
        equipment.IsPublicLinkActive = true;
        equipment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return Result<string>.Success(newPublicId);
    }

    private async Task<string> GenerateUniquePublicIdAsync(CancellationToken ct)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var candidate = new string(RandomNumberGenerator.GetItems<char>(PublicIdAlphabet, PublicIdLength));
            var exists = await _db.Equipment.IgnoreQueryFilters().AnyAsync(e => e.PublicId == candidate, ct);
            if (!exists)
                return candidate;
        }

        return Guid.NewGuid().ToString("N")[..21];
    }
}
