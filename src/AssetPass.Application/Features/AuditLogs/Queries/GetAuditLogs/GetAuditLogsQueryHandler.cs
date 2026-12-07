using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.AuditLogs.Queries.GetAuditLogs;

public sealed class AuditLogDto
{
    public Guid Id { get; init; }
    public string EntityType { get; init; } = string.Empty;
    public Guid EntityId { get; init; }
    public string Action { get; init; } = string.Empty;
    public string? OldValues { get; init; }
    public string? NewValues { get; init; }
    public string? UserEmail { get; init; }
    public DateTime Timestamp { get; init; }
}

public sealed class GetAuditLogsQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? EntityType { get; init; }
    public Guid? EntityId { get; init; }
}

public sealed class GetAuditLogsQueryHandler
{
    private readonly IApplicationDbContext _db;

    public GetAuditLogsQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PaginatedResult<AuditLogDto>> HandleAsync(
        GetAuditLogsQuery query,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 20 : (query.PageSize > 100 ? 100 : query.PageSize);

        var dbQuery = _db.AuditLogs
            .AsNoTracking()
            .Where(a => a.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.EntityType))
            dbQuery = dbQuery.Where(a => a.EntityType == query.EntityType.Trim());

        if (query.EntityId.HasValue)
            dbQuery = dbQuery.Where(a => a.EntityId == query.EntityId.Value);

        var totalCount = await dbQuery.CountAsync(ct);

        var items = await dbQuery
            .OrderByDescending(a => a.Timestamp)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AuditLogDto
            {
                Id = a.Id,
                EntityType = a.EntityType,
                EntityId = a.EntityId,
                Action = a.Action,
                OldValues = a.OldValues,
                NewValues = a.NewValues,
                UserEmail = a.UserEmail,
                Timestamp = a.Timestamp
            })
            .ToListAsync(ct);

        return new PaginatedResult<AuditLogDto>(items, totalCount, page, pageSize);
    }
}
