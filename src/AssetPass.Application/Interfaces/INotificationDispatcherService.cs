namespace AssetPass.Application.Interfaces;

/// <summary>
/// Evaluates maintenance schedules and warranties to generate deduplicated notifications.
/// </summary>
public interface INotificationDispatcherService
{
    Task<int> DispatchTenantAlertsAsync(Guid tenantId, CancellationToken ct = default);
    Task<int> DispatchAllTenantsAlertsAsync(CancellationToken ct = default);
}
