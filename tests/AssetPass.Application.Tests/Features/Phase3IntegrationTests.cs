using AssetPass.Application.Features.Clients.Commands.CreateClient;
using AssetPass.Application.Features.Equipment.Commands.ChangeEquipmentStatus;
using AssetPass.Application.Features.Equipment.Commands.CreateEquipment;
using AssetPass.Application.Features.Equipment.Commands.DeleteEquipment;
using AssetPass.Application.Features.Equipment.Commands.UploadEquipmentPhoto;
using AssetPass.Application.Features.Equipment.Queries.GetEquipment;
using AssetPass.Application.Features.EquipmentCategories.Commands.CreateEquipmentCategory;
using AssetPass.Application.Features.Establishments.Commands.CreateEstablishment;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using AssetPass.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AssetPass.Application.Tests.Features;

public class Phase3IntegrationTests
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

    private sealed class FakeFileStorageService : IFileStorageService
    {
        public List<string> DeletedPaths { get; } = new();

        public Task<string> StoreFileAsync(Stream fileStream, string fileName, string contentType, string folder, CancellationToken ct = default)
            => Task.FromResult($"{folder}/{Guid.NewGuid()}_{fileName}");

        public Task<Stream?> GetFileAsync(string storagePath, CancellationToken ct = default)
            => Task.FromResult<Stream?>(new MemoryStream(new byte[] { 1, 2, 3 }));

        public Task<bool> DeleteFileAsync(string storagePath, CancellationToken ct = default)
        {
            DeletedPaths.Add(storagePath);
            return Task.FromResult(true);
        }

        public Task<bool> FileExistsAsync(string storagePath, CancellationToken ct = default)
            => Task.FromResult(true);
    }

    private static TestDbContext CreateDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new TestDbContext(options);
    }

    [Fact]
    public async Task EndToEndBusinessWorkflow_CreatesEntitiesChangesStatusUploadsPhotoAndRetires()
    {
        await using var db = CreateDb(nameof(EndToEndBusinessWorkflow_CreatesEntitiesChangesStatusUploadsPhotoAndRetires));
        var tenantId = Guid.NewGuid();

        var clientResult = await new CreateClientCommandHandler(db, new CreateClientCommandValidator())
            .HandleAsync(new CreateClientCommand { Name = "Hotel Caribe", ClientType = ClientType.Business }, tenantId);
        Assert.True(clientResult.IsSuccess);

        var estResult = await new CreateEstablishmentCommandHandler(db, new CreateEstablishmentCommandValidator())
            .HandleAsync(new CreateEstablishmentCommand { ClientId = clientResult.Data, Name = "Torre Este" }, tenantId);
        Assert.True(estResult.IsSuccess);

        var catResult = await new CreateEquipmentCategoryCommandHandler(db, new CreateEquipmentCategoryCommandValidator())
            .HandleAsync(new CreateEquipmentCategoryCommand { Name = "HVAC", DisplayOrder = 1 }, tenantId);
        Assert.True(catResult.IsSuccess);

        var eqResult = await new CreateEquipmentCommandHandler(db, new CreateEquipmentCommandValidator())
            .HandleAsync(new CreateEquipmentCommand
            {
                ClientId = clientResult.Data,
                EstablishmentId = estResult.Data,
                CategoryId = catResult.Data,
                Name = "Chiller Principal",
                Brand = "Carrier"
            }, tenantId);
        Assert.True(eqResult.IsSuccess);

        var statusResult = await new ChangeEquipmentStatusCommandHandler(db)
            .HandleAsync(eqResult.Data, EquipmentStatus.InMaintenance, tenantId);
        Assert.True(statusResult.IsSuccess);

        var storage = new FakeFileStorageService();
        await using var photoStream = new MemoryStream(new byte[] { 0x89, 0x50, 0x4E, 0x47 });
        var photoResult = await new UploadEquipmentPhotoCommandHandler(db, storage)
            .HandleAsync(new UploadEquipmentPhotoCommand
            {
                EquipmentId = eqResult.Data,
                FileStream = photoStream,
                FileName = "chiller.png",
                ContentType = "image/png",
                FileSizeBytes = 4
            }, tenantId);
        Assert.True(photoResult.IsSuccess);

        var list = await new GetEquipmentQueryHandler(db)
            .HandleAsync(new GetEquipmentQuery { Page = 1, PageSize = 10 }, tenantId);
        Assert.Single(list.Items);
        Assert.Equal(21, list.Items[0].PublicId.Length);
        Assert.Equal("InMaintenance", list.Items[0].Status);
        Assert.NotNull(list.Items[0].PhotoPath);

        var deleteResult = await new DeleteEquipmentCommandHandler(db)
            .HandleAsync(eqResult.Data, tenantId);
        Assert.True(deleteResult.IsSuccess);

        var retired = await db.Equipment.FirstAsync(e => e.Id == eqResult.Data);
        Assert.Equal(EquipmentStatus.Retired, retired.Status);
        Assert.False(retired.IsPublicLinkActive);
    }

    [Fact]
    public async Task CrossTenantIsolation_TenantBCannotAttachEquipmentToTenantAClient()
    {
        await using var db = CreateDb(nameof(CrossTenantIsolation_TenantBCannotAttachEquipmentToTenantAClient));
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();

        var clientA = await new CreateClientCommandHandler(db, new CreateClientCommandValidator())
            .HandleAsync(new CreateClientCommand { Name = "Cliente Tenant A", ClientType = ClientType.Business }, tenantA);
        var categoryB = await new CreateEquipmentCategoryCommandHandler(db, new CreateEquipmentCategoryCommandValidator())
            .HandleAsync(new CreateEquipmentCategoryCommand { Name = "Generadores", DisplayOrder = 1 }, tenantB);

        var eqResult = await new CreateEquipmentCommandHandler(db, new CreateEquipmentCommandValidator())
            .HandleAsync(new CreateEquipmentCommand
            {
                ClientId = clientA.Data,
                CategoryId = categoryB.Data,
                Name = "Intento Cross-Tenant"
            }, tenantB);

        Assert.False(eqResult.IsSuccess);
        Assert.Equal("Cliente no encontrado en la empresa.", eqResult.Error);
    }

    [Fact]
    public async Task UploadPhoto_InvalidExtension_FailsValidation()
    {
        await using var db = CreateDb(nameof(UploadPhoto_InvalidExtension_FailsValidation));
        var storage = new FakeFileStorageService();
        var handler = new UploadEquipmentPhotoCommandHandler(db, storage);

        await using var stream = new MemoryStream(new byte[] { 1, 2, 3 });
        var result = await handler.HandleAsync(new UploadEquipmentPhotoCommand
        {
            EquipmentId = Guid.NewGuid(),
            FileStream = stream,
            FileName = "malware.exe",
            ContentType = "application/octet-stream",
            FileSizeBytes = 3
        }, Guid.NewGuid());

        Assert.False(result.IsSuccess);
    }
}
