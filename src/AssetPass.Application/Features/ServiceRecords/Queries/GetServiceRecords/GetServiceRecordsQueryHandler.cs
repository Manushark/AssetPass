using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.ServiceRecords.Queries.GetServiceRecords;

public sealed class ServiceRecordDto
{
    public Guid Id { get; init; }
    public Guid EquipmentId { get; init; }
    public string EquipmentName { get; init; } = string.Empty;
    public Guid? ServiceOrderId { get; init; }
    public string ServiceType { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? Observations { get; init; }
    public DateTime ServiceDate { get; init; }
    public int? DurationMinutes { get; init; }
    public DateTime? NextServiceDate { get; init; }
    public bool IsPublic { get; init; }
    public DateTime CreatedAt { get; init; }
}

public sealed class GetServiceRecordsQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public Guid? EquipmentId { get; init; }
    public ServiceType? ServiceType { get; init; }
}

public sealed class GetServiceRecordsQueryHandler
{
    private readonly IApplicationDbContext _db;

    public GetServiceRecordsQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PaginatedResult<ServiceRecordDto>> HandleAsync(
        GetServiceRecordsQuery query,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 20 : (query.PageSize > 100 ? 100 : query.PageSize);

        var dbQuery = _db.ServiceRecords
            .AsNoTracking()
            .Include(r => r.Equipment)
            .Where(r => r.TenantId == tenantId);

        if (query.EquipmentId.HasValue)
            dbQuery = dbQuery.Where(r => r.EquipmentId == query.EquipmentId.Value);

        if (query.ServiceType.HasValue)
            dbQuery = dbQuery.Where(r => r.ServiceType == query.ServiceType.Value);

        var totalCount = await dbQuery.CountAsync(ct);

        var items = await dbQuery
            .OrderByDescending(r => r.ServiceDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new ServiceRecordDto
            {
                Id = r.Id,
                EquipmentId = r.EquipmentId,
                EquipmentName = r.Equipment.Name,
                ServiceOrderId = r.ServiceOrderId,
                ServiceType = r.ServiceType.ToString(),
                Title = r.Title,
                Description = r.Description,
                Observations = r.Observations,
                ServiceDate = r.ServiceDate,
                DurationMinutes = r.DurationMinutes,
                NextServiceDate = r.NextServiceDate,
                IsPublic = r.IsPublic,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync(ct);

        return new PaginatedResult<ServiceRecordDto>(items, totalCount, page, pageSize);
    }
}
