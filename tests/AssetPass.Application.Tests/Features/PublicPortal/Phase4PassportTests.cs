using AssetPass.Application.Features.Equipment.Commands.RegeneratePassport;
using AssetPass.Application.Features.Equipment.Commands.RevokePassport;
using AssetPass.Application.Features.PublicPortal.Queries.GetPublicEquipmentPassport;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AssetPass.Application.Tests.Features.PublicPortal;

public class Phase4PassportTests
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
    public async Task GetPublicPassport_RespectsVisibilityFlagsAndProtectsSensitiveData()
    {
        await using var db = CreateDb(nameof(GetPublicPassport_RespectsVisibilityFlagsAndProtectsSensitiveData));
        var tenantId = Guid.NewGuid();
        var catId = Guid.NewGuid();
        var clientId = Guid.NewGuid();

        db.Tenants.Add(new Tenant
        {
            Id = tenantId,
            CommercialName = "ClimaTech SRL",
            Phone = "809-555-0100",
            Email = "info@climatech.do",
            IsActive = true,
            ShowCompanyInfoInPublicPortal = false,
            ShowEquipmentPhotoInPublicPortal = false,
            ShowWarrantyInPublicPortal = false
        });
        db.Clients.Add(new Client { Id = clientId, TenantId = tenantId, Name = "Secreto SA", ClientType = ClientType.Business });
        db.EquipmentCategories.Add(new EquipmentCategory { Id = catId, TenantId = tenantId, Name = "HVAC" });
        db.Equipment.Add(new Domain.Entities.Equipment
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ClientId = clientId,
            CategoryId = catId,
            Name = "Chiller Central",
            PublicId = "PubId_123456789012345",
            IsPublicLinkActive = true,
            PhotoPath = "equipment/photo.png",
            Status = EquipmentStatus.Active
        });
        await db.SaveChangesAsync();

        var handler = new GetPublicEquipmentPassportQueryHandler(db);
        var result = await handler.HandleAsync("PubId_123456789012345");

        Assert.True(result.IsSuccess);
        Assert.False(result.Data!.IsRevoked);
        Assert.Equal("Chiller Central", result.Data.Name);
        Assert.Null(result.Data.CompanyName);
        Assert.False(result.Data.HasPhoto);
        Assert.False(result.Data.ShowWarranty);
    }

    [Fact]
    public async Task RevokeAndRegeneratePassport_UpdatesLinkStateAndPublicId()
    {
        await using var db = CreateDb(nameof(RevokeAndRegeneratePassport_UpdatesLinkStateAndPublicId));
        var tenantId = Guid.NewGuid();
        var catId = Guid.NewGuid();
        var eqId = Guid.NewGuid();

        db.Tenants.Add(new Tenant { Id = tenantId, CommercialName = "ClimaTech", IsActive = true });
        db.EquipmentCategories.Add(new EquipmentCategory { Id = catId, TenantId = tenantId, Name = "HVAC" });
        db.Equipment.Add(new Domain.Entities.Equipment
        {
            Id = eqId,
            TenantId = tenantId,
            ClientId = Guid.NewGuid(),
            CategoryId = catId,
            Name = "Bomba Hidráulica",
            PublicId = "OriginalPublicId12345",
            IsPublicLinkActive = true,
            Status = EquipmentStatus.Active
        });
        await db.SaveChangesAsync();

        var revoke = await new RevokeEquipmentPassportCommandHandler(db).HandleAsync(eqId, tenantId);
        Assert.True(revoke.IsSuccess);

        var revokedView = await new GetPublicEquipmentPassportQueryHandler(db).HandleAsync("OriginalPublicId12345");
        Assert.True(revokedView.IsSuccess);
        Assert.True(revokedView.Data!.IsRevoked);

        var regen = await new RegenerateEquipmentPassportCommandHandler(db).HandleAsync(eqId, tenantId);
        Assert.True(regen.IsSuccess);
        Assert.NotEqual("OriginalPublicId12345", regen.Data);
        Assert.Equal(21, regen.Data!.Length);

        var activeView = await new GetPublicEquipmentPassportQueryHandler(db).HandleAsync(regen.Data);
        Assert.True(activeView.IsSuccess);
        Assert.False(activeView.Data!.IsRevoked);
    }
}
