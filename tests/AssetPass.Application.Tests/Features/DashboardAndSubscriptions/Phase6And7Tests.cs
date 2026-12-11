using AssetPass.Application.Features.Clients.Commands.CreateClient;
using AssetPass.Application.Features.Dashboard.Queries.GetDashboardMetrics;
using AssetPass.Application.Features.Notifications.Services;
using AssetPass.Application.Features.Subscriptions;
using AssetPass.Application.Features.Subscriptions.Services;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AssetPass.Application.Tests.Features.DashboardAndSubscriptions;

public class Phase6And7Tests
{
    private sealed class TestDbContext : DbContext, IApplicationDbContext
    {
        public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }
        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Establishment> Establishments => Set<Establishment>();
        public DbSet<Domain.Entities.Equipment> Equipment => Set<Domain.Entities.Equipment>();
        public DbSet<EquipmentCategory> EquipmentCategories => Set<EquipmentCategory>();
        public DbSet<ServiceRecord> ServiceRecords => Set<ServiceRecord>();
        public DbSet<ServiceRecordAttachment> ServiceRecordAttachments => Set<ServiceRecordAttachment>();
        public DbSet<ServiceOrder> ServiceOrders => Set<ServiceOrder>();
        public DbSet<ServiceOrderAttachment> ServiceOrderAttachments => Set<ServiceOrderAttachment>();
        public DbSet<Warranty> Warranties => Set<Warranty>();
        public DbSet<MaintenanceSchedule> MaintenanceSchedules => Set<MaintenanceSchedule>();
        public DbSet<Plan> Plans => Set<Plan>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<UserInvitation> UserInvitations => Set<UserInvitation>();
    }

    private sealed class FakePaymentGateway : IPaymentGatewayService
    {
        public Task<CheckoutSessionResult> CreateCheckoutSessionAsync(
            Guid tenantId, Guid planId, decimal amount, string currency, CancellationToken ct = default)
            => Task.FromResult(new CheckoutSessionResult { Success = true, SessionId = "chk_test", CheckoutUrl = "/ok" });

        public Task<bool> CancelExternalSubscriptionAsync(Guid tenantId, CancellationToken ct = default)
            => Task.FromResult(true);
    }

    private static TestDbContext CreateDb(string name)
        => new(new DbContextOptionsBuilder<TestDbContext>().UseInMemoryDatabase(name).Options);

    [Fact]
    public async Task NotificationDispatcher_PreventsDuplicateNotificationsOnSameDay()
    {
        await using var db = CreateDb(nameof(NotificationDispatcher_PreventsDuplicateNotificationsOnSameDay));
        var tenantId = Guid.NewGuid();
        var eqId = Guid.NewGuid();

        db.Tenants.Add(new Tenant { Id = tenantId, CommercialName = "TestCo", IsActive = true });
        db.ApplicationUsers.Add(new ApplicationUser
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Email = "owner@test.do",
            FirstName = "Owner",
            LastName = "Test",
            IdentityUserId = "id-1",
            Role = UserRole.Owner,
            IsActive = true
        });
        db.Equipment.Add(new Domain.Entities.Equipment
        {
            Id = eqId,
            TenantId = tenantId,
            ClientId = Guid.NewGuid(),
            CategoryId = Guid.NewGuid(),
            Name = "Compresor 10HP",
            PublicId = "PubNotif1234567890123",
            Status = EquipmentStatus.Active
        });
        db.MaintenanceSchedules.Add(new MaintenanceSchedule
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            EquipmentId = eqId,
            FrequencyDays = 30,
            NextMaintenanceDate = DateTime.UtcNow.AddDays(-1),
            IsActive = true
        });
        await db.SaveChangesAsync();

        var dispatcher = new NotificationDispatcherService(db);
        var firstRun = await dispatcher.DispatchTenantAlertsAsync(tenantId);
        var secondRun = await dispatcher.DispatchTenantAlertsAsync(tenantId);

        Assert.Equal(1, firstRun);
        Assert.Equal(0, secondRun);
    }

    [Fact]
    public async Task SubscriptionLimitService_EnforcesPlanClientLimitAndPlanUpgrade()
    {
        await using var db = CreateDb(nameof(SubscriptionLimitService_EnforcesPlanClientLimitAndPlanUpgrade));
        var tenantId = Guid.NewGuid();
        var starterId = Guid.NewGuid();
        var proId = Guid.NewGuid();

        db.Plans.AddRange(
            new Plan { Id = starterId, Name = "Starter", MaxClients = 1, MaxEquipment = 5, MaxUsers = 2, MonthlyPriceDop = 1500m, IsActive = true },
            new Plan { Id = proId, Name = "Pro", MaxClients = 50, MaxEquipment = 500, MaxUsers = 10, MonthlyPriceDop = 3900m, IsActive = true }
        );
        db.Tenants.Add(new Tenant
        {
            Id = tenantId,
            CommercialName = "Pyme SRL",
            PlanId = starterId,
            SubscriptionStatus = SubscriptionStatus.Active,
            IsActive = true
        });
        await db.SaveChangesAsync();

        var limitService = new SubscriptionLimitService(db);
        var clientHandler = new CreateClientCommandHandler(db, new CreateClientCommandValidator(), limitService);

        var first = await clientHandler.HandleAsync(new CreateClientCommand { Name = "Cliente 1", ClientType = ClientType.Business }, tenantId);
        var second = await clientHandler.HandleAsync(new CreateClientCommand { Name = "Cliente 2", ClientType = ClientType.Business }, tenantId);

        Assert.True(first.IsSuccess);
        Assert.False(second.IsSuccess);
        Assert.Contains("límite de clientes", second.Error);

        var subHandler = new SubscriptionServiceHandler(db, new FakePaymentGateway());
        var upgrade = await subHandler.ChangePlanAsync(tenantId, proId);
        Assert.True(upgrade.IsSuccess);

        var thirdAfterUpgrade = await clientHandler.HandleAsync(new CreateClientCommand { Name = "Cliente 2", ClientType = ClientType.Business }, tenantId);
        Assert.True(thirdAfterUpgrade.IsSuccess);
    }

    [Fact]
    public async Task GetDashboardMetrics_ReturnsTenantScopedAggregates()
    {
        await using var db = CreateDb(nameof(GetDashboardMetrics_ReturnsTenantScopedAggregates));
        var tenantId = Guid.NewGuid();

        db.Equipment.Add(new Domain.Entities.Equipment
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ClientId = Guid.NewGuid(),
            CategoryId = Guid.NewGuid(),
            Name = "Equipo Dash",
            PublicId = "PubDash12345678901234",
            Status = EquipmentStatus.InMaintenance
        });
        db.ServiceOrders.Add(new ServiceOrder
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            OrderNumber = "SO-1",
            Title = "Revisión",
            Status = ServiceOrderStatus.Pending,
            EquipmentId = Guid.NewGuid(),
            ClientId = Guid.NewGuid()
        });
        await db.SaveChangesAsync();

        var metrics = await new GetDashboardMetricsQueryHandler(db).HandleAsync(tenantId);
        Assert.True(metrics.IsSuccess);
        Assert.Equal(1, metrics.Data!.TotalEquipment);
        Assert.Equal(1, metrics.Data.InMaintenanceEquipment);
        Assert.Equal(1, metrics.Data.PendingOrders);
    }
}
