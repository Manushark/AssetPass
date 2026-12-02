using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Equipment.Queries.GetEquipment;

public sealed class GetEquipmentQueryHandler
{
    private readonly IApplicationDbContext _db;

    public GetEquipmentQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PaginatedResult<EquipmentDto>> HandleAsync(
        GetEquipmentQuery query,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 10 : (query.PageSize > 100 ? 100 : query.PageSize);

        var dbQuery = _db.Equipment
            .AsNoTracking()
            .Include(e => e.Client)
            .Include(e => e.Establishment)
            .Include(e => e.Category)
            .Where(e => e.TenantId == tenantId);

        if (query.ClientId.HasValue)
            dbQuery = dbQuery.Where(e => e.ClientId == query.ClientId.Value);

        if (query.EstablishmentId.HasValue)
            dbQuery = dbQuery.Where(e => e.EstablishmentId == query.EstablishmentId.Value);

        if (query.CategoryId.HasValue)
            dbQuery = dbQuery.Where(e => e.CategoryId == query.CategoryId.Value);

        if (query.Status.HasValue)
            dbQuery = dbQuery.Where(e => e.Status == query.Status.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            dbQuery = dbQuery.Where(e =>
                e.Name.ToLower().Contains(search) ||
                e.PublicId.ToLower().Contains(search) ||
                (e.Brand != null && e.Brand.ToLower().Contains(search)) ||
                (e.Model != null && e.Model.ToLower().Contains(search)) ||
                (e.SerialNumber != null && e.SerialNumber.ToLower().Contains(search)) ||
                e.Client.Name.ToLower().Contains(search));
        }

        var totalCount = await dbQuery.CountAsync(ct);

        var items = await dbQuery
            .OrderByDescending(e => e.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EquipmentDto
            {
                Id = e.Id,
                PublicId = e.PublicId,
                IsPublicLinkActive = e.IsPublicLinkActive,
                Name = e.Name,
                Brand = e.Brand,
                Model = e.Model,
                SerialNumber = e.SerialNumber,
                Status = e.Status.ToString(),
                PhotoPath = e.PhotoPath,
                ClientId = e.ClientId,
                ClientName = e.Client.Name,
                EstablishmentId = e.EstablishmentId,
                EstablishmentName = e.Establishment != null ? e.Establishment.Name : null,
                CategoryId = e.CategoryId,
                CategoryName = e.Category.Name,
                CreatedAt = e.CreatedAt
            })
            .ToListAsync(ct);

        return new PaginatedResult<EquipmentDto>(items, totalCount, page, pageSize);
    }
}
