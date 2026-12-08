using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Notifications.Services;

public sealed class NotificationDispatcherService : INotificationDispatcherService
{
    private readonly IApplicationDbContext _db;

    public NotificationDispatcherService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<int> DispatchAllTenantsAlertsAsync(CancellationToken ct = default)
    {
        var tenantIds = await _db.Tenants
            .AsNoTracking()
            .Where(t => t.IsActive)
            .Select(t => t.Id)
            .ToListAsync(ct);

        var totalCreated = 0;
        foreach (var tenantId in tenantIds)
        {
            totalCreated += await DispatchTenantAlertsAsync(tenantId, ct);
        }
        return totalCreated;
    }

    public async Task<int> DispatchTenantAlertsAsync(Guid tenantId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var today = now.ToString("yyyy-MM-dd");
        var soonMaintenanceCutoff = now.AddDays(7);
        var soonWarrantyCutoff = now.AddDays(30);

        var recipients = await _db.ApplicationUsers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(u => u.TenantId == tenantId && u.IsActive &&
                        (u.Role == UserRole.Owner || u.Role == UserRole.Administrator))
            .Select(u => u.Id)
            .ToListAsync(ct);

        if (recipients.Count == 0)
            return 0;

        var existingKeys = (await _db.Notifications
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(n => n.TenantId == tenantId && n.DeduplicationKey != null)
            .Select(n => new { n.RecipientUserId, n.DeduplicationKey })
            .ToListAsync(ct))
            .Select(x => $"{x.RecipientUserId}:{x.DeduplicationKey}")
            .ToHashSet();

        var newNotifications = new List<Notification>();

        var schedules = await _db.MaintenanceSchedules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(m => m.Equipment)
            .Where(m => m.TenantId == tenantId && m.IsActive && m.NextMaintenanceDate.HasValue && m.NextMaintenanceDate.Value <= soonMaintenanceCutoff)
            .ToListAsync(ct);

        foreach (var s in schedules)
        {
            var isOverdue = s.NextMaintenanceDate!.Value < now;
            var type = isOverdue ? NotificationType.MaintenanceOverdue : NotificationType.MaintenanceDue;
            var dedupKey = $"{type}:{s.Id}:{today}";
            var title = isOverdue ? "Mantenimiento Vencido" : "Mantenimiento Próximo";
            var msg = isOverdue
                ? $"El equipo {s.Equipment.Name} tiene un mantenimiento vencido desde {s.NextMaintenanceDate:yyyy-MM-dd}."
                : $"El equipo {s.Equipment.Name} requiere mantenimiento el {s.NextMaintenanceDate:yyyy-MM-dd}.";

            AddForRecipients(recipients, existingKeys, newNotifications, tenantId, type, title, msg, s.Id, nameof(MaintenanceSchedule), dedupKey, now);
        }

        var warranties = await _db.Warranties
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(w => w.Equipment)
            .Where(w => w.TenantId == tenantId && w.Status != WarrantyStatus.Voided && w.EndDate <= soonWarrantyCutoff)
            .ToListAsync(ct);

        foreach (var w in warranties)
        {
            var isExpired = w.EndDate <= now;
            var type = isExpired ? NotificationType.WarrantyExpired : NotificationType.WarrantyExpiringSoon;
            var dedupKey = $"{type}:{w.Id}:{today}";
            var title = isExpired ? "Garantía Vencida" : "Garantía Por Vencer";
            var msg = isExpired
                ? $"La garantía de {w.Equipment.Name} ({w.Provider}) venció el {w.EndDate:yyyy-MM-dd}."
                : $"La garantía de {w.Equipment.Name} ({w.Provider}) vence el {w.EndDate:yyyy-MM-dd}.";

            AddForRecipients(recipients, existingKeys, newNotifications, tenantId, type, title, msg, w.Id, nameof(Warranty), dedupKey, now);
        }

        if (newNotifications.Count > 0)
        {
            _db.Notifications.AddRange(newNotifications);
            await _db.SaveChangesAsync(ct);
        }

        return newNotifications.Count;
    }

    private static void AddForRecipients(
        List<Guid> recipients,
        HashSet<string> existingKeys,
        List<Notification> target,
        Guid tenantId,
        NotificationType type,
        string title,
        string message,
        Guid referenceId,
        string referenceType,
        string dedupKey,
        DateTime now)
    {
        foreach (var userId in recipients)
        {
            var composite = $"{userId}:{dedupKey}";
            if (existingKeys.Contains(composite))
                continue;

            existingKeys.Add(composite);
            target.Add(new Notification
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                RecipientUserId = userId,
                Type = type,
                Title = title,
                Message = message,
                IsRead = false,
                ReferenceId = referenceId,
                ReferenceType = referenceType,
                DeduplicationKey = dedupKey,
                CreatedAt = now
            });
        }
    }
}
