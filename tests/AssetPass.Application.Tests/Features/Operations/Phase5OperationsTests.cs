using AssetPass.Application.Features.AuditLogs.Queries.GetAuditLogs;
using AssetPass.Application.Features.MaintenanceSchedules.Commands.CreateMaintenanceSchedule;
using AssetPass.Application.Features.MaintenanceSchedules.Queries.GetMaintenanceSchedules;
using AssetPass.Application.Features.ServiceOrders.Commands.ChangeServiceOrderStatus;
using AssetPass.Application.Features.ServiceOrders.Commands.CreateServiceOrder;
using AssetPass.Application.Features.ServiceRecords.Queries.GetServiceRecords;
using AssetPass.Application.Features.Warranties.Commands.CreateWarranty;
using AssetPass.Application.Features.Warranties.Queries.GetWarranties;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AssetPass.Application.Tests.Features.Operations;

public class Phase5OperationsTests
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

    private static TestDbContext CreateDb(string name)
        => new(new DbContextOptionsBuilder<TestDbContext>().UseInMemoryDatabase(name).Options);

    [Fact]
    public async Task CompletingMaintenanceOrder_CreatesServiceRecordUpdatesScheduleAndLogsAudit()
    {
        await using var db = CreateDb(nameof(CompletingMaintenanceOrder_CreatesServiceRecordUpdatesScheduleAndLogsAudit));
        var tenantId = Guid.NewGuid();
        var eqId = Guid.NewGuid();
        var clientId = Guid.NewGuid();

        db.Clients.Add(new Client { Id = clientId, TenantId = tenantId, Name = "Cliente Op", ClientType = ClientType.Business });
        db.EquipmentCategories.Add(new EquipmentCategory { Id = Guid.NewGuid(), TenantId = tenantId, Name = "HVAC" });
        db.Equipment.Add(new Domain.Entities.Equipment
        {
            Id = eqId,
            TenantId = tenantId,
            ClientId = clientId,
            CategoryId = Guid.NewGuid(),
            Name = "Unidad A1",
            PublicId = "PubOp1234567890123456",
            Status = EquipmentStatus.Active
        });
        await db.SaveChangesAsync();

        var scheduleResult = await new CreateMaintenanceScheduleCommandHandler(db).HandleAsync(
            new CreateMaintenanceScheduleCommand
            {
                EquipmentId = eqId,
                FrequencyDays = 30,
                NextMaintenanceDate = DateTime.UtcNow.AddDays(-2) // overdue
            }, tenantId);
        Assert.True(scheduleResult.IsSuccess);

        var overdueList = await new GetMaintenanceSchedulesQueryHandler(db)
            .HandleAsync(new GetMaintenanceSchedulesQuery { OnlyOverdue = true }, tenantId);
        Assert.Single(overdueList.Items);
        Assert.True(overdueList.Items[0].IsOverdue);

        var orderResult = await new CreateServiceOrderCommandHandler(db, new CreateServiceOrderCommandValidator())
            .HandleAsync(new CreateServiceOrderCommand
            {
                EquipmentId = eqId,
                ServiceType = ServiceType.Maintenance,
                Title = "Mantenimiento Trimestral"
            }, tenantId, "user-1", "tech@assetpass.do");
        Assert.True(orderResult.IsSuccess);

        var completeResult = await new ChangeServiceOrderStatusCommandHandler(db)
            .HandleAsync(orderResult.Data, new ChangeServiceOrderStatusRequest
            {
                Status = ServiceOrderStatus.Completed,
                Observations = "Limpieza de filtros y revisión de presión",
                DurationMinutes = 45
            }, tenantId, "user-1", "tech@assetpass.do");
        Assert.True(completeResult.IsSuccess);

        var history = await new GetServiceRecordsQueryHandler(db).HandleAsync(new GetServiceRecordsQuery { EquipmentId = eqId }, tenantId);
        Assert.Single(history.Items);
        Assert.Equal("Mantenimiento Trimestral", history.Items[0].Title);

        var afterSchedule = await new GetMaintenanceSchedulesQueryHandler(db)
            .HandleAsync(new GetMaintenanceSchedulesQuery { OnlyOverdue = true }, tenantId);
        Assert.Empty(afterSchedule.Items);

        var audits = await new GetAuditLogsQueryHandler(db).HandleAsync(new GetAuditLogsQuery(), tenantId);
        Assert.Equal(2, audits.TotalCount);
    }

    [Fact]
    public async Task CreateWarranty_DetectsExpiringSoonAlert()
    {
        await using var db = CreateDb(nameof(CreateWarranty_DetectsExpiringSoonAlert));
        var tenantId = Guid.NewGuid();
        var eqId = Guid.NewGuid();

        db.Equipment.Add(new Domain.Entities.Equipment
        {
            Id = eqId,
            TenantId = tenantId,
            ClientId = Guid.NewGuid(),
            CategoryId = Guid.NewGuid(),
            Name = "Generador 50kVA",
            PublicId = "GenPub123456789012345",
            Status = EquipmentStatus.Active
        });
        await db.SaveChangesAsync();

        var warrantyResult = await new CreateWarrantyCommandHandler(db).HandleAsync(new CreateWarrantyCommand
        {
            EquipmentId = eqId,
            Provider = "Caterpillar",
            StartDate = DateTime.UtcNow.AddMonths(-11),
            EndDate = DateTime.UtcNow.AddDays(15)
        }, tenantId);
        Assert.True(warrantyResult.IsSuccess);

        var expiring = await new GetWarrantiesQueryHandler(db)
            .HandleAsync(new GetWarrantiesQuery { ExpiringSoonOnly = true }, tenantId);
        Assert.Single(expiring.Items);
        Assert.True(expiring.Items[0].IsExpiringSoon);
    }
}
