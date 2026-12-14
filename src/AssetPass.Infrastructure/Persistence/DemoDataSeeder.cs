using AssetPass.Domain.Entities;
using AssetPass.Domain.Enums;
using AssetPass.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Infrastructure.Persistence;

/// <summary>
/// Seeds realistic demo data and a demo Owner login user in Development environment only.
/// Idempotent: safely skips entities that already exist.
/// </summary>
public static class DemoDataSeeder
{
    public const string DemoEmail = "demo@assetpass.do";
    public const string DemoPassword = "DemoPass123!";

    public static async Task SeedDemoDataAsync(
        ApplicationDbContext db,
        UserManager<AppIdentityUser> userManager)
    {
        var now = DateTime.UtcNow;
        var tenant = await db.Tenants.FirstOrDefaultAsync(t => t.Email == "contacto@climatech.do");

        if (tenant is null)
        {
            var proPlan = await db.Plans.FirstOrDefaultAsync(p => p.Name == "Pro");
            var tenantId = Guid.NewGuid();
            tenant = new Tenant
            {
                Id = tenantId,
                CommercialName = "ClimaTech Dominicana SRL",
                LegalName = "ClimaTech Servicios Técnicos SRL",
                Rnc = "131-99887-1",
                Phone = "+1-809-555-0199",
                Email = "contacto@climatech.do",
                Address = "Av. 27 de Febrero #250, Santo Domingo",
                Currency = "DOP",
                TimeZone = "America/Santo_Domingo",
                Locale = "es-DO",
                PlanId = proPlan?.Id,
                SubscriptionStatus = SubscriptionStatus.Trial,
                TrialEndDate = now.AddDays(14),
                IsActive = true,
                CreatedAt = now
            };
            db.Tenants.Add(tenant);

            var catHvac = new EquipmentCategory
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Name = "Climatización y HVAC",
                Description = "Chillers, manejadoras y unidades split",
                Icon = "ac_unit",
                DisplayOrder = 1,
                IsDefault = true,
                IsActive = true,
                CreatedAt = now
            };
            var catGen = new EquipmentCategory
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Name = "Generadores Eléctricos",
                Description = "Plantas de emergencia diésel y gas",
                Icon = "bolt",
                DisplayOrder = 2,
                IsDefault = true,
                IsActive = true,
                CreatedAt = now
            };
            db.EquipmentCategories.AddRange(catHvac, catGen);

            var client = new Client
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Name = "Hotel Caribe Resort",
                ClientType = ClientType.Business,
                Phone = "+1-809-555-2200",
                Email = "mantenimiento@hotelcaribe.do",
                Address = "Bávaro, Punta Cana",
                IsActive = true,
                CreatedAt = now
            };
            db.Clients.Add(client);

            var establishment = new Establishment
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                ClientId = client.Id,
                Name = "Torre Principal",
                Address = "Ala Norte, Cuarto de Máquinas",
                ContactPerson = "Ing. Marcos Pérez",
                Phone = "+1-809-555-2205",
                IsActive = true,
                CreatedAt = now
            };
            db.Establishments.Add(establishment);

            var equipment = new Equipment
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                ClientId = client.Id,
                EstablishmentId = establishment.Id,
                CategoryId = catHvac.Id,
                Name = "Chiller Carrier 30XA-120",
                PublicId = "DemoChiller30XA120Pass",
                IsPublicLinkActive = true,
                Brand = "Carrier",
                Model = "30XA-120",
                SerialNumber = "SN-DEMO-2026-001",
                Description = "Enfriador de agua principal para climatización central.",
                Status = EquipmentStatus.Active,
                InstallationDate = now.AddMonths(-6),
                CreatedAt = now
            };
            db.Equipment.Add(equipment);

            db.MaintenanceSchedules.Add(new MaintenanceSchedule
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                EquipmentId = equipment.Id,
                FrequencyDays = 90,
                LastMaintenanceDate = now.AddDays(-85),
                NextMaintenanceDate = now.AddDays(5),
                Description = "Limpieza de condensador y revisión de presiones",
                IsActive = true,
                CreatedAt = now
            });

            db.Warranties.Add(new Warranty
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                EquipmentId = equipment.Id,
                Provider = "Carrier Dominicana",
                StartDate = now.AddMonths(-6),
                EndDate = now.AddMonths(18),
                Conditions = "Cobertura total de compresores y tarjeta electrónica.",
                Status = WarrantyStatus.Active,
                CreatedAt = now
            });

            await db.SaveChangesAsync();
        }

        // Ensure demo Owner login user exists (idempotent)
        var existingIdentity = await userManager.FindByEmailAsync(DemoEmail);
        if (existingIdentity is null)
        {
            var appUserId = Guid.NewGuid();
            var identityUser = new AppIdentityUser
            {
                UserName = DemoEmail,
                Email = DemoEmail,
                EmailConfirmed = true,
                TenantId = tenant.Id,
                ApplicationUserId = appUserId
            };

            var createResult = await userManager.CreateAsync(identityUser, DemoPassword);
            if (createResult.Succeeded)
            {
                await userManager.AddToRoleAsync(identityUser, "Owner");

                db.ApplicationUsers.Add(new ApplicationUser
                {
                    Id = appUserId,
                    TenantId = tenant.Id,
                    IdentityUserId = identityUser.Id,
                    FirstName = "Admin",
                    LastName = "Demo",
                    Email = DemoEmail,
                    Role = UserRole.Owner,
                    IsActive = true,
                    CreatedAt = now
                });
                await db.SaveChangesAsync();
            }
        }
    }
}
