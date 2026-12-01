using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.EquipmentCategories.Commands.DeleteEquipmentCategory;

public sealed class DeleteEquipmentCategoryCommandHandler
{
    private readonly IApplicationDbContext _db;

    public DeleteEquipmentCategoryCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result> HandleAsync(
        Guid categoryId,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var category = await _db.EquipmentCategories
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.TenantId == tenantId, ct);

        if (category is null)
            return Result.NotFound("Categoría de equipo no encontrada.");

        // Soft delete to preserve historical equipment classification
        category.IsActive = false;
        category.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
