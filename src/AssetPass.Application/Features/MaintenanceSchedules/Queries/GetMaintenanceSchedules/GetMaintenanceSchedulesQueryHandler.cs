using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.MaintenanceSchedules.Queries.GetMaintenanceSchedules;

public sealed class MaintenanceScheduleDto
{
    public Guid Id { get; init; }
    public Guid EquipmentId { get; init; }
    public string EquipmentName { get; init; } = string.Empty;
    public int FrequencyDays { get; init; }
    public DateTime? LastMaintenanceDate { get; init; }
    public DateTime? NextMaintenanceDate { get; init; }
    public string? Description { get; init; }
    public bool IsActive { get; init; }
    public bool IsOverdue { get; init; }
    public bool IsDueSoon { get; init; }
}

public sealed class GetMaintenanceSchedulesQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public Guid? EquipmentId { get; init; }
    public bool OnlyOverdue { get; init; }
    public bool OnlyDueSoon { get; init; }
}

public sealed class GetMaintenanceSchedulesQueryHandler
{
    private readonly IApplicationDbContext _db;

    public GetMaintenanceSchedulesQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PaginatedResult<MaintenanceScheduleDto>> HandleAsync(
        GetMaintenanceSchedulesQuery query,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 20 : (query.PageSize > 100 ? 100 : query.PageSize);
        var now = DateTime.UtcNow;
        var soonCutoff = now.AddDays(7);

        var dbQuery = _db.MaintenanceSchedules
            .AsNoTracking()
            .Include(m => m.Equipment)
            .Where(m => m.TenantId == tenantId && m.IsActive);

        if (query.EquipmentId.HasValue)
            dbQuery = dbQuery.Where(m => m.EquipmentId == query.EquipmentId.Value);

        if (query.OnlyOverdue)
            dbQuery = dbQuery.Where(m => m.NextMaintenanceDate.HasValue && m.NextMaintenanceDate.Value < now);

        if (query.OnlyDueSoon)
            dbQuery = dbQuery.Where(m => m.NextMaintenanceDate.HasValue
                && m.NextMaintenanceDate.Value >= now
                && m.NextMaintenanceDate.Value <= soonCutoff);

        var totalCount = await dbQuery.CountAsync(ct);

        var items = await dbQuery
            .OrderBy(m => m.NextMaintenanceDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new MaintenanceScheduleDto
            {
                Id = m.Id,
                EquipmentId = m.EquipmentId,
                EquipmentName = m.Equipment.Name,
                FrequencyDays = m.FrequencyDays,
                LastMaintenanceDate = m.LastMaintenanceDate,
                NextMaintenanceDate = m.NextMaintenanceDate,
                Description = m.Description,
                IsActive = m.IsActive,
                IsOverdue = m.NextMaintenanceDate.HasValue && m.NextMaintenanceDate.Value < now,
                IsDueSoon = m.NextMaintenanceDate.HasValue
                    && m.NextMaintenanceDate.Value >= now
                    && m.NextMaintenanceDate.Value <= soonCutoff
            })
            .ToListAsync(ct);

        return new PaginatedResult<MaintenanceScheduleDto>(items, totalCount, page, pageSize);
    }
}
