using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Subscriptions;

public sealed class PlanDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal MonthlyPriceDop { get; init; }
    public string Currency { get; init; } = "DOP";
    public int MaxUsers { get; init; }
    public int MaxEquipment { get; init; }
    public int MaxClients { get; init; }
    public int TrialDays { get; init; }
    public bool HasApiAccess { get; init; }
    public bool HasAdvancedReporting { get; init; }
    public bool HasCustomBranding { get; init; }
    public bool HasPrioritySupport { get; init; }
}

public sealed class CurrentSubscriptionDto
{
    public string Status { get; init; } = string.Empty;
    public Guid? PlanId { get; init; }
    public string PlanName { get; init; } = "Trial";
    public DateTime? TrialEndDate { get; init; }
    public DateTime? SubscriptionStartDate { get; init; }
    public DateTime? SubscriptionEndDate { get; init; }
    public int UsersCount { get; init; }
    public int ClientsCount { get; init; }
    public int EquipmentCount { get; init; }
    public int? MaxUsers { get; init; }
    public int? MaxClients { get; init; }
    public int? MaxEquipment { get; init; }
}

public sealed class ChangePlanRequest
{
    public Guid PlanId { get; init; }
}

public sealed class SubscriptionServiceHandler
{
    private readonly IApplicationDbContext _db;
    private readonly IPaymentGatewayService _paymentGateway;

    public SubscriptionServiceHandler(IApplicationDbContext db, IPaymentGatewayService paymentGateway)
    {
        _db = db;
        _paymentGateway = paymentGateway;
    }

    public async Task<List<PlanDto>> GetPlansAsync(CancellationToken ct = default)
    {
        return await _db.Plans
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.DisplayOrder)
            .Select(p => new PlanDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                MonthlyPriceDop = p.MonthlyPriceDop,
                Currency = p.Currency,
                MaxUsers = p.MaxUsers,
                MaxEquipment = p.MaxEquipment,
                MaxClients = p.MaxClients,
                TrialDays = p.TrialDays,
                HasApiAccess = p.HasApiAccess,
                HasAdvancedReporting = p.HasAdvancedReporting,
                HasCustomBranding = p.HasCustomBranding,
                HasPrioritySupport = p.HasPrioritySupport
            })
            .ToListAsync(ct);
    }

    public async Task<Result<CurrentSubscriptionDto>> GetCurrentAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _db.Tenants
            .AsNoTracking()
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == tenantId, ct);

        if (tenant is null)
            return Result<CurrentSubscriptionDto>.NotFound("Empresa no encontrada.");

        var usersCount = await _db.ApplicationUsers.CountAsync(u => u.TenantId == tenantId && u.IsActive, ct);
        var clientsCount = await _db.Clients.CountAsync(c => c.TenantId == tenantId && c.IsActive, ct);
        var equipmentCount = await _db.Equipment.CountAsync(e => e.TenantId == tenantId && e.Status != EquipmentStatus.Retired, ct);

        return Result<CurrentSubscriptionDto>.Success(new CurrentSubscriptionDto
        {
            Status = tenant.SubscriptionStatus.ToString(),
            PlanId = tenant.PlanId,
            PlanName = tenant.Plan?.Name ?? "Período de Prueba",
            TrialEndDate = tenant.TrialEndDate,
            SubscriptionStartDate = tenant.SubscriptionStartDate,
            SubscriptionEndDate = tenant.SubscriptionEndDate,
            UsersCount = usersCount,
            ClientsCount = clientsCount,
            EquipmentCount = equipmentCount,
            MaxUsers = tenant.Plan?.MaxUsers,
            MaxClients = tenant.Plan?.MaxClients,
            MaxEquipment = tenant.Plan?.MaxEquipment
        });
    }

    public async Task<Result<CheckoutSessionResult>> ChangePlanAsync(Guid tenantId, Guid planId, CancellationToken ct = default)
    {
        var tenant = await _db.Tenants.FirstOrDefaultAsync(t => t.Id == tenantId, ct);
        if (tenant is null)
            return Result<CheckoutSessionResult>.NotFound("Empresa no encontrada.");

        var plan = await _db.Plans.FirstOrDefaultAsync(p => p.Id == planId && p.IsActive, ct);
        if (plan is null)
            return Result<CheckoutSessionResult>.NotFound("Plan de suscripción no encontrado.");

        var checkout = await _paymentGateway.CreateCheckoutSessionAsync(tenantId, planId, plan.MonthlyPriceDop, plan.Currency, ct);
        if (!checkout.Success)
            return Result<CheckoutSessionResult>.Failure(checkout.ErrorMessage ?? "Error al procesar el pago.");

        var now = DateTime.UtcNow;
        tenant.PlanId = plan.Id;
        tenant.SubscriptionStatus = SubscriptionStatus.Active;
        tenant.SubscriptionStartDate = now;
        tenant.SubscriptionEndDate = now.AddMonths(1);
        tenant.UpdatedAt = now;

        await _db.SaveChangesAsync(ct);

        return Result<CheckoutSessionResult>.Success(checkout);
    }

    public async Task<Result> CancelAsync(Guid tenantId, CancellationToken ct = default)
    {
        var tenant = await _db.Tenants.FirstOrDefaultAsync(t => t.Id == tenantId, ct);
        if (tenant is null)
            return Result.NotFound("Empresa no encontrada.");

        await _paymentGateway.CancelExternalSubscriptionAsync(tenantId, ct);
        tenant.SubscriptionStatus = SubscriptionStatus.Cancelled;
        tenant.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
