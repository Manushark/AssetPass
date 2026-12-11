using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.ServiceOrders.Queries.GetServiceOrders;

public sealed class GetServiceOrdersQueryHandler
{
    private readonly IApplicationDbContext _db;

    public GetServiceOrdersQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PaginatedResult<ServiceOrderDto>> HandleAsync(
        GetServiceOrdersQuery query,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 10 : (query.PageSize > 100 ? 100 : query.PageSize);

        var dbQuery = _db.ServiceOrders
            .AsNoTracking()
            .Include(o => o.Equipment)
            .Include(o => o.Client)
            .Where(o => o.TenantId == tenantId);

        if (query.Status.HasValue)
            dbQuery = dbQuery.Where(o => o.Status == query.Status.Value);

        if (query.ServiceType.HasValue)
            dbQuery = dbQuery.Where(o => o.ServiceType == query.ServiceType.Value);

        if (query.EquipmentId.HasValue)
            dbQuery = dbQuery.Where(o => o.EquipmentId == query.EquipmentId.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            dbQuery = dbQuery.Where(o =>
                o.OrderNumber.ToLower().Contains(search) ||
                o.Title.ToLower().Contains(search) ||
                o.Equipment.Name.ToLower().Contains(search) ||
                o.Client.Name.ToLower().Contains(search));
        }

        var totalCount = await dbQuery.CountAsync(ct);

        var items = await dbQuery
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new ServiceOrderDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                ServiceType = o.ServiceType.ToString(),
                Title = o.Title,
                Description = o.Description,
                Status = o.Status.ToString(),
                ScheduledDate = o.ScheduledDate,
                CompletedDate = o.CompletedDate,
                Priority = o.Priority,
                EquipmentId = o.EquipmentId,
                EquipmentName = o.Equipment.Name,
                ClientId = o.ClientId,
                ClientName = o.Client.Name,
                AttachmentsCount = o.Attachments.Count,
                CreatedAt = o.CreatedAt
            })
            .ToListAsync(ct);

        return new PaginatedResult<ServiceOrderDto>(items, totalCount, page, pageSize);
    }
}
