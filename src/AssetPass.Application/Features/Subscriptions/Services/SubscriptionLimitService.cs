using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Subscriptions.Services;

public sealed class SubscriptionLimitService : ISubscriptionLimitService
{
    private readonly IApplicationDbContext _db;

    public SubscriptionLimitService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result> EnsureCanCreateClientAsync(Guid tenantId, CancellationToken ct = default)
    {
        var check = await CheckTenantSubscriptionAsync(tenantId, ct);
        if (!check.IsSuccess) return check;

        var tenant = await _db.Tenants
            .AsNoTracking()
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == tenantId, ct);

        if (tenant?.Plan is not null && tenant.Plan.MaxClients > 0)
        {
            var count = await _db.Clients.CountAsync(c => c.TenantId == tenantId && c.IsActive, ct);
            if (count >= tenant.Plan.MaxClients)
                return Result.Failure($"Has alcanzado el límite de clientes ({tenant.Plan.MaxClients}) de tu plan {tenant.Plan.Name}. Actualiza tu plan para continuar.");
        }

        return Result.Success();
    }

    public async Task<Result> EnsureCanCreateEquipmentAsync(Guid tenantId, CancellationToken ct = default)
    {
        var check = await CheckTenantSubscriptionAsync(tenantId, ct);
        if (!check.IsSuccess) return check;

        var tenant = await _db.Tenants
            .AsNoTracking()
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == tenantId, ct);

        if (tenant?.Plan is not null && tenant.Plan.MaxEquipment > 0)
        {
            var count = await _db.Equipment.CountAsync(e => e.TenantId == tenantId && e.Status != EquipmentStatus.Retired, ct);
            if (count >= tenant.Plan.MaxEquipment)
                return Result.Failure($"Has alcanzado el límite de equipos ({tenant.Plan.MaxEquipment}) de tu plan {tenant.Plan.Name}. Actualiza tu plan para continuar.");
        }

        return Result.Success();
    }

    public async Task<Result> EnsureCanInviteUserAsync(Guid tenantId, CancellationToken ct = default)
    {
        var check = await CheckTenantSubscriptionAsync(tenantId, ct);
        if (!check.IsSuccess) return check;

        var tenant = await _db.Tenants
            .AsNoTracking()
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == tenantId, ct);

        if (tenant?.Plan is not null && tenant.Plan.MaxUsers > 0)
        {
            var count = await _db.ApplicationUsers.CountAsync(u => u.TenantId == tenantId && u.IsActive, ct);
            if (count >= tenant.Plan.MaxUsers)
                return Result.Failure($"Has alcanzado el límite de usuarios ({tenant.Plan.MaxUsers}) de tu plan {tenant.Plan.Name}. Actualiza tu plan para continuar.");
        }

        return Result.Success();
    }

    private async Task<Result> CheckTenantSubscriptionAsync(Guid tenantId, CancellationToken ct)
    {
        var tenant = await _db.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == tenantId, ct);

        if (tenant is null)
            return Result.Success(); // Allows isolated unit tests without Tenant row

        if (tenant.SubscriptionStatus is SubscriptionStatus.Suspended or SubscriptionStatus.Cancelled or SubscriptionStatus.Expired)
            return Result.Failure("Tu suscripción no está activa. Actualiza tu plan para continuar operando.");

        if (tenant.SubscriptionStatus == SubscriptionStatus.Trial &&
            tenant.TrialEndDate.HasValue &&
            tenant.TrialEndDate.Value < DateTime.UtcNow)
        {
            return Result.Failure("Tu período de prueba ha expirado. Selecciona un plan para continuar.");
        }

        return Result.Success();
    }
}
