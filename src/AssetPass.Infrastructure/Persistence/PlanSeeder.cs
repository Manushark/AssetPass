using AssetPass.Domain.Entities;
using AssetPass.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Infrastructure.Persistence;

public static class PlanSeeder
{
    public static async Task SeedPlansAsync(ApplicationDbContext db)
    {
        if (await db.Plans.AnyAsync())
            return;

        var now = DateTime.UtcNow;
        var plans = new[]
        {
            new Plan
            {
                Id = Guid.NewGuid(),
                Name = "Starter",
                Description = "Ideal para técnicos independientes y talleres pequeños.",
                MonthlyPriceDop = 1500m,
                Currency = "DOP",
                MaxUsers = 2,
                MaxClients = 20,
                MaxEquipment = 100,
                DisplayOrder = 1,
                TrialDays = 14,
                IsActive = true,
                HasApiAccess = false,
                HasAdvancedReporting = false,
                HasCustomBranding = false,
                HasPrioritySupport = false,
                CreatedAt = now
            },
            new Plan
            {
                Id = Guid.NewGuid(),
                Name = "Pro",
                Description = "Para empresas de mantenimiento en crecimiento.",
                MonthlyPriceDop = 3900m,
                Currency = "DOP",
                MaxUsers = 10,
                MaxClients = 150,
                MaxEquipment = 1000,
                DisplayOrder = 2,
                TrialDays = 14,
                IsActive = true,
                HasApiAccess = true,
                HasAdvancedReporting = true,
                HasCustomBranding = true,
                HasPrioritySupport = false,
                CreatedAt = now
            },
            new Plan
            {
                Id = Guid.NewGuid(),
                Name = "Enterprise",
                Description = "Capacidad ilimitada y soporte prioritario.",
                MonthlyPriceDop = 8900m,
                Currency = "DOP",
                MaxUsers = 100,
                MaxClients = 5000,
                MaxEquipment = 50000,
                DisplayOrder = 3,
                TrialDays = 30,
                IsActive = true,
                HasApiAccess = true,
                HasAdvancedReporting = true,
                HasCustomBranding = true,
                HasPrioritySupport = true,
                CreatedAt = now
            }
        };

        db.Plans.AddRange(plans);
        await db.SaveChangesAsync();
    }
}
