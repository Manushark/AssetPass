using AssetPass.Application.Common;

namespace AssetPass.Application.Interfaces;

/// <summary>
/// Enforces subscription status, trial expiration, and plan feature limits.
/// </summary>
public interface ISubscriptionLimitService
{
    Task<Result> EnsureCanCreateClientAsync(Guid tenantId, CancellationToken ct = default);
    Task<Result> EnsureCanCreateEquipmentAsync(Guid tenantId, CancellationToken ct = default);
    Task<Result> EnsureCanInviteUserAsync(Guid tenantId, CancellationToken ct = default);
}
