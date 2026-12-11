using AssetPass.Application.Features.Clients.Commands.DeleteClient;
using AssetPass.Application.Features.Clients.Commands.UpdateClient;
using AssetPass.Application.Features.Clients.Queries.GetClientById;
using AssetPass.Application.Features.Equipment.Commands.ChangeEquipmentStatus;
using AssetPass.Application.Features.Equipment.Commands.RevokePassport;
using AssetPass.Application.Features.Equipment.Queries.GetEquipmentById;
using AssetPass.Application.Features.Notifications.Commands.MarkNotificationRead;
using AssetPass.Application.Features.PublicPortal.Queries.GetPublicEquipmentPassport;
using AssetPass.Application.Features.ServiceOrders.Commands.ChangeServiceOrderStatus;
using AssetPass.Application.Features.Users.Commands.ChangeUserRole;
using AssetPass.Application.Features.Users.Commands.InviteUser;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AssetPass.Application.Tests.Security;

public class Phase8SecurityTests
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

    private sealed class FakeIdentityService : IIdentityService
    {
        public Task<(string? IdentityUserId, string[] Errors)> CreateUserAsync(string email, string password, Guid tenantId, Guid applicationUserId, string role, CancellationToken ct = default) =>
            Task.FromResult<(string?, string[])>((null, []));
        public Task<IdentityUserData?> CheckPasswordAsync(string email, string password, CancellationToken ct = default) =>
            Task.FromResult<IdentityUserData?>(null);
        public Task<IdentityUserData?> FindByEmailAsync(string email, CancellationToken ct = default) =>
            Task.FromResult<IdentityUserData?>(null);
        public Task<string?> GeneratePasswordResetTokenAsync(string email, CancellationToken ct = default) =>
            Task.FromResult<string?>(null);
        public Task<(bool Success, string[] Errors)> ResetPasswordAsync(string email, string token, string newPassword, CancellationToken ct = default) =>
            Task.FromResult((false, Array.Empty<string>()));
        public Task<(bool Success, string[] Errors)> ChangePasswordAsync(string identityUserId, string currentPassword, string newPassword, CancellationToken ct = default) =>
            Task.FromResult((false, Array.Empty<string>()));
        public Task ChangeUserRoleAsync(string identityUserId, string oldRole, string newRole, CancellationToken ct = default) =>
            Task.CompletedTask;
    }

    private static TestDbContext CreateDb(string name)
        => new(new DbContextOptionsBuilder<TestDbContext>().UseInMemoryDatabase(name).Options);

    [Fact]
    public async Task IdorPrevention_TenantBCannotAccessOrMutateTenantAResources()
    {
        await using var db = CreateDb(nameof(IdorPrevention_TenantBCannotAccessOrMutateTenantAResources));
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();

        var clientId = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var equipmentId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var notifId = Guid.NewGuid();

        db.Clients.Add(new Client { Id = clientId, TenantId = tenantA, Name = "Cliente A", ClientType = ClientType.Business });
        db.EquipmentCategories.Add(new EquipmentCategory { Id = categoryId, TenantId = tenantA, Name = "Cat A" });
        db.Equipment.Add(new Domain.Entities.Equipment
        {
            Id = equipmentId,
            TenantId = tenantA,
            ClientId = clientId,
            CategoryId = categoryId,
            Name = "Equipo A",
            PublicId = "SecPubId1234567890123",
            Status = EquipmentStatus.Active
        });
        db.ServiceOrders.Add(new ServiceOrder
        {
            Id = orderId,
            TenantId = tenantA,
            OrderNumber = "SO-A",
            Title = "Orden A",
            EquipmentId = equipmentId,
            ClientId = clientId,
            Status = ServiceOrderStatus.Pending
        });
        db.Notifications.Add(new Notification
        {
            Id = notifId,
            TenantId = tenantA,
            RecipientUserId = Guid.NewGuid(),
            Title = "Alerta A",
            Message = "Privada"
        });
        await db.SaveChangesAsync();

        // All Tenant B attempts against Tenant A IDs must fail with NotFound
        var getClient = await new GetClientByIdQueryHandler(db).HandleAsync(clientId, tenantB);
        var updateClient = await new UpdateClientCommandHandler(db, new UpdateClientCommandValidator())
            .HandleAsync(new UpdateClientCommand { ClientId = clientId, Name = "Hacked", ClientType = ClientType.Business }, tenantB);
        var deleteClient = await new DeleteClientCommandHandler(db).HandleAsync(clientId, tenantB);
        var getEq = await new GetEquipmentByIdQueryHandler(db).HandleAsync(equipmentId, tenantB);
        var statusEq = await new ChangeEquipmentStatusCommandHandler(db).HandleAsync(equipmentId, EquipmentStatus.OutOfService, tenantB);
        var revokeEq = await new RevokeEquipmentPassportCommandHandler(db).HandleAsync(equipmentId, tenantB);
        var statusOrder = await new ChangeServiceOrderStatusCommandHandler(db)
            .HandleAsync(orderId, new ChangeServiceOrderStatusRequest { Status = ServiceOrderStatus.Completed }, tenantB);
        var markNotif = await new MarkNotificationReadCommandHandler(db).HandleAsync(notifId, tenantB);

        Assert.False(getClient.IsSuccess);
        Assert.False(updateClient.IsSuccess);
        Assert.False(deleteClient.IsSuccess);
        Assert.False(getEq.IsSuccess);
        Assert.False(statusEq.IsSuccess);
        Assert.False(revokeEq.IsSuccess);
        Assert.False(statusOrder.IsSuccess);
        Assert.False(markNotif.IsSuccess);
    }

    [Fact]
    public async Task PrivilegeEscalation_AdminCannotPromoteToOwnerAndTechCannotChangeRoles()
    {
        await using var db = CreateDb(nameof(PrivilegeEscalation_AdminCannotPromoteToOwnerAndTechCannotChangeRoles));
        var tenantId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var techId = Guid.NewGuid();
        var targetId = Guid.NewGuid();

        db.ApplicationUsers.AddRange(
            new ApplicationUser { Id = adminId, TenantId = tenantId, Email = "admin@t.do", IdentityUserId = "a", Role = UserRole.Administrator, IsActive = true },
            new ApplicationUser { Id = techId, TenantId = tenantId, Email = "tech@t.do", IdentityUserId = "t", Role = UserRole.Technician, IsActive = true },
            new ApplicationUser { Id = targetId, TenantId = tenantId, Email = "viewer@t.do", IdentityUserId = "v", Role = UserRole.Viewer, IsActive = true }
        );
        await db.SaveChangesAsync();

        var roleHandler = new ChangeUserRoleCommandHandler(db, new FakeIdentityService());

        // Admin cannot promote someone to Owner
        var adminPromoteOwner = await roleHandler.HandleAsync(
            new ChangeUserRoleCommand { TargetUserId = targetId, NewRole = UserRole.Owner },
            tenantId, adminId, UserRole.Administrator);
        Assert.False(adminPromoteOwner.IsSuccess);

        // Technician cannot change roles
        var techChangeRole = await roleHandler.HandleAsync(
            new ChangeUserRoleCommand { TargetUserId = targetId, NewRole = UserRole.Administrator },
            tenantId, techId, UserRole.Technician);
        Assert.False(techChangeRole.IsSuccess);

        // User cannot modify own role
        var selfChange = await roleHandler.HandleAsync(
            new ChangeUserRoleCommand { TargetUserId = adminId, NewRole = UserRole.Owner },
            tenantId, adminId, UserRole.Administrator);
        Assert.False(selfChange.IsSuccess);
    }

    [Fact]
    public async Task PublicPortalSecurity_RevokedPassportLeaksZeroEquipmentOrTenantData()
    {
        await using var db = CreateDb(nameof(PublicPortalSecurity_RevokedPassportLeaksZeroEquipmentOrTenantData));
        var tenantId = Guid.NewGuid();
        var catId = Guid.NewGuid();
        db.Tenants.Add(new Tenant { Id = tenantId, CommercialName = "Secret Corp", Phone = "809-000-0000", IsActive = true });
        db.EquipmentCategories.Add(new EquipmentCategory { Id = catId, TenantId = tenantId, Name = "HVAC" });
        db.Equipment.Add(new Domain.Entities.Equipment
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ClientId = Guid.NewGuid(),
            CategoryId = catId,
            Name = "Confidential Asset",
            SerialNumber = "SECRET-SN-999",
            PublicId = "RevokedPubId123456789",
            IsPublicLinkActive = false,
            Status = EquipmentStatus.Active
        });
        await db.SaveChangesAsync();

        var res = await new GetPublicEquipmentPassportQueryHandler(db).HandleAsync("RevokedPubId123456789");

        Assert.True(res.IsSuccess);
        Assert.True(res.Data!.IsRevoked);
        Assert.Null(res.Data.Name);
        Assert.Null(res.Data.SerialNumber);
        Assert.Null(res.Data.CompanyName);
        Assert.Null(res.Data.CompanyPhone);
    }
}
