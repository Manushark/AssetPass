using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.EquipmentCategories.Queries.GetEquipmentCategories;

public sealed class GetEquipmentCategoriesQueryHandler
{
    private readonly IApplicationDbContext _db;

    public GetEquipmentCategoriesQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PaginatedResult<EquipmentCategoryDto>> HandleAsync(
        GetEquipmentCategoriesQuery query,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 20 : (query.PageSize > 100 ? 100 : query.PageSize);

        var dbQuery = _db.EquipmentCategories
            .AsNoTracking()
            .Where(c => c.TenantId == tenantId);

        if (query.IsActive.HasValue)
            dbQuery = dbQuery.Where(c => c.IsActive == query.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            dbQuery = dbQuery.Where(c =>
                c.Name.ToLower().Contains(search) ||
                (c.Description != null && c.Description.ToLower().Contains(search)));
        }

        var totalCount = await dbQuery.CountAsync(ct);

        var items = await dbQuery
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new EquipmentCategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Icon = c.Icon,
                DisplayOrder = c.DisplayOrder,
                IsDefault = c.IsDefault,
                IsActive = c.IsActive,
                EquipmentCount = c.Equipment.Count,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync(ct);

        return new PaginatedResult<EquipmentCategoryDto>(items, totalCount, page, pageSize);
    }
}
