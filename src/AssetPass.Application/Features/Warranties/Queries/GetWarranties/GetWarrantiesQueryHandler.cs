using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Warranties.Queries.GetWarranties;

public sealed class WarrantyDto
{
    public Guid Id { get; init; }
    public Guid EquipmentId { get; init; }
    public string EquipmentName { get; init; } = string.Empty;
    public string Provider { get; init; } = string.Empty;
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public string? Conditions { get; init; }
    public string Status { get; init; } = string.Empty;
    public bool IsCurrentlyActive { get; init; }
    public bool IsExpiringSoon { get; init; }
}

public sealed class GetWarrantiesQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public Guid? EquipmentId { get; init; }
    public bool ExpiringSoonOnly { get; init; }
}

public sealed class GetWarrantiesQueryHandler
{
    private readonly IApplicationDbContext _db;

    public GetWarrantiesQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PaginatedResult<WarrantyDto>> HandleAsync(
        GetWarrantiesQuery query,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 20 : (query.PageSize > 100 ? 100 : query.PageSize);
        var now = DateTime.UtcNow;
        var soonCutoff = now.AddDays(30);

        var dbQuery = _db.Warranties
            .AsNoTracking()
            .Include(w => w.Equipment)
            .Where(w => w.TenantId == tenantId && w.Status != WarrantyStatus.Voided);

        if (query.EquipmentId.HasValue)
            dbQuery = dbQuery.Where(w => w.EquipmentId == query.EquipmentId.Value);

        if (query.ExpiringSoonOnly)
            dbQuery = dbQuery.Where(w => w.EndDate > now && w.EndDate <= soonCutoff);

        var totalCount = await dbQuery.CountAsync(ct);

        var items = await dbQuery
            .OrderBy(w => w.EndDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(w => new WarrantyDto
            {
                Id = w.Id,
                EquipmentId = w.EquipmentId,
                EquipmentName = w.Equipment.Name,
                Provider = w.Provider,
                StartDate = w.StartDate,
                EndDate = w.EndDate,
                Conditions = w.Conditions,
                Status = w.Status.ToString(),
                IsCurrentlyActive = w.EndDate > now,
                IsExpiringSoon = w.EndDate > now && w.EndDate <= soonCutoff
            })
            .ToListAsync(ct);

        return new PaginatedResult<WarrantyDto>(items, totalCount, page, pageSize);
    }
}
