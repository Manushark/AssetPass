using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.EquipmentCategories.Queries.GetEquipmentCategoryById;

public sealed class GetEquipmentCategoryByIdQueryHandler
{
    private readonly IApplicationDbContext _db;

    public GetEquipmentCategoryByIdQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<EquipmentCategoryDetailDto>> HandleAsync(
        Guid categoryId,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var category = await _db.EquipmentCategories
            .AsNoTracking()
            .Where(c => c.Id == categoryId && c.TenantId == tenantId)
            .Select(c => new EquipmentCategoryDetailDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Icon = c.Icon,
                DisplayOrder = c.DisplayOrder,
                IsDefault = c.IsDefault,
                IsActive = c.IsActive,
                EquipmentCount = c.Equipment.Count,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            })
            .FirstOrDefaultAsync(ct);

        if (category is null)
            return Result<EquipmentCategoryDetailDto>.NotFound("Categoría de equipo no encontrada.");

        return Result<EquipmentCategoryDetailDto>.Success(category);
    }
}
