using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Notifications.Queries.GetNotifications;

public sealed class NotificationDto
{
    public Guid Id { get; init; }
    public string Type { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public bool IsRead { get; init; }
    public DateTime? ReadAt { get; init; }
    public Guid? ReferenceId { get; init; }
    public string? ReferenceType { get; init; }
    public DateTime CreatedAt { get; init; }
}

public sealed class GetNotificationsQuery
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public bool UnreadOnly { get; init; }
}

public sealed class GetNotificationsQueryHandler
{
    private readonly IApplicationDbContext _db;

    public GetNotificationsQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PaginatedResult<NotificationDto>> HandleAsync(
        GetNotificationsQuery query,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 20 : (query.PageSize > 100 ? 100 : query.PageSize);

        var dbQuery = _db.Notifications
            .AsNoTracking()
            .Where(n => n.TenantId == tenantId);

        if (query.UnreadOnly)
            dbQuery = dbQuery.Where(n => !n.IsRead);

        var totalCount = await dbQuery.CountAsync(ct);

        var items = await dbQuery
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                Type = n.Type.ToString(),
                Title = n.Title,
                Message = n.Message,
                IsRead = n.IsRead,
                ReadAt = n.ReadAt,
                ReferenceId = n.ReferenceId,
                ReferenceType = n.ReferenceType,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync(ct);

        return new PaginatedResult<NotificationDto>(items, totalCount, page, pageSize);
    }
}
