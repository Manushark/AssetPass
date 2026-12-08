using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Dashboard.Queries.GetDashboardMetrics;

public sealed class DashboardMetricsDto
{
    // Equipment statistics
    public int TotalEquipment { get; init; }
    public int ActiveEquipment { get; init; }
    public int InMaintenanceEquipment { get; init; }
    public int OutOfServiceEquipment { get; init; }
    public int RetiredEquipment { get; init; }

    // Maintenance overview
    public int ActiveMaintenanceSchedules { get; init; }
    public int OverdueMaintenanceCount { get; init; }
    public int DueSoonMaintenanceCount { get; init; }

    // Service order statistics
    public int PendingOrders { get; init; }
    public int ScheduledOrders { get; init; }
    public int InProgressOrders { get; init; }
    public int CompletedOrders { get; init; }

    // Warranty alerts
    public int ActiveWarrantiesCount { get; init; }
    public int ExpiringSoonWarrantiesCount { get; init; }
    public int ExpiredWarrantiesCount { get; init; }

    // Notifications
    public int UnreadNotificationsCount { get; init; }

    // Recent activity feed
    public List<RecentActivityItemDto> RecentActivity { get; init; } = new();
}

public sealed class RecentActivityItemDto
{
    public string EntityType { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;
    public string? UserEmail { get; init; }
    public DateTime Timestamp { get; init; }
}

public sealed class GetDashboardMetricsQueryHandler
{
    private readonly IApplicationDbContext _db;

    public GetDashboardMetricsQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<DashboardMetricsDto>> HandleAsync(
        Guid tenantId,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var maintenanceSoonCutoff = now.AddDays(7);
        var warrantySoonCutoff = now.AddDays(30);

        var equipment = await _db.Equipment
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId)
            .Select(e => e.Status)
            .ToListAsync(ct);

        var schedules = await _db.MaintenanceSchedules
            .AsNoTracking()
            .Where(m => m.TenantId == tenantId && m.IsActive)
            .Select(m => m.NextMaintenanceDate)
            .ToListAsync(ct);

        var orders = await _db.ServiceOrders
            .AsNoTracking()
            .Where(o => o.TenantId == tenantId)
            .Select(o => o.Status)
            .ToListAsync(ct);

        var warranties = await _db.Warranties
            .AsNoTracking()
            .Where(w => w.TenantId == tenantId && w.Status != WarrantyStatus.Voided)
            .Select(w => w.EndDate)
            .ToListAsync(ct);

        var unreadNotifications = await _db.Notifications
            .AsNoTracking()
            .CountAsync(n => n.TenantId == tenantId && !n.IsRead, ct);

        var recentActivity = await _db.AuditLogs
            .AsNoTracking()
            .Where(a => a.TenantId == tenantId)
            .OrderByDescending(a => a.Timestamp)
            .Take(10)
            .Select(a => new RecentActivityItemDto
            {
                EntityType = a.EntityType,
                Action = a.Action,
                UserEmail = a.UserEmail,
                Timestamp = a.Timestamp
            })
            .ToListAsync(ct);

        var dto = new DashboardMetricsDto
        {
            TotalEquipment = equipment.Count,
            ActiveEquipment = equipment.Count(s => s == EquipmentStatus.Active),
            InMaintenanceEquipment = equipment.Count(s => s == EquipmentStatus.InMaintenance),
            OutOfServiceEquipment = equipment.Count(s => s == EquipmentStatus.OutOfService),
            RetiredEquipment = equipment.Count(s => s == EquipmentStatus.Retired),

            ActiveMaintenanceSchedules = schedules.Count,
            OverdueMaintenanceCount = schedules.Count(d => d.HasValue && d.Value < now),
            DueSoonMaintenanceCount = schedules.Count(d => d.HasValue && d.Value >= now && d.Value <= maintenanceSoonCutoff),

            PendingOrders = orders.Count(s => s == ServiceOrderStatus.Pending),
            ScheduledOrders = orders.Count(s => s == ServiceOrderStatus.Scheduled),
            InProgressOrders = orders.Count(s => s == ServiceOrderStatus.InProgress),
            CompletedOrders = orders.Count(s => s == ServiceOrderStatus.Completed),

            ActiveWarrantiesCount = warranties.Count(end => end > now),
            ExpiringSoonWarrantiesCount = warranties.Count(end => end > now && end <= warrantySoonCutoff),
            ExpiredWarrantiesCount = warranties.Count(end => end <= now),

            UnreadNotificationsCount = unreadNotifications,
            RecentActivity = recentActivity
        };

        return Result<DashboardMetricsDto>.Success(dto);
    }
}
