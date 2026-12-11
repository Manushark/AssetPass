using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.PublicPortal.Queries.GetPublicEquipmentPassport;

public sealed class GetPublicEquipmentPassportQueryHandler
{
    private readonly IApplicationDbContext _db;

    public GetPublicEquipmentPassportQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<PublicEquipmentPassportDto>> HandleAsync(
        string publicId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(publicId))
            return Result<PublicEquipmentPassportDto>.NotFound("Pasaporte digital no encontrado.");

        var normalizedId = publicId.Trim();

        var equipment = await _db.Equipment
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.PublicId == normalizedId, ct);

        if (equipment is null)
            return Result<PublicEquipmentPassportDto>.NotFound("Pasaporte digital no encontrado.");

        if (!equipment.IsPublicLinkActive)
        {
            return Result<PublicEquipmentPassportDto>.Success(new PublicEquipmentPassportDto
            {
                PublicId = equipment.PublicId,
                IsRevoked = true,
                RevokedMessage = "Este enlace de pasaporte digital ha sido revocado por el administrador."
            });
        }

        var tenant = await _db.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == equipment.TenantId && t.IsActive, ct);

        if (tenant is null)
            return Result<PublicEquipmentPassportDto>.NotFound("Pasaporte digital no disponible.");

        var dto = new PublicEquipmentPassportDto
        {
            PublicId = equipment.PublicId,
            IsRevoked = false,
            Name = equipment.Name,
            Brand = equipment.Brand,
            Model = equipment.Model,
            SerialNumber = equipment.SerialNumber,
            CategoryName = equipment.Category.Name,
            Status = equipment.Status.ToString(),
            InstallationDate = equipment.InstallationDate,
            HasPhoto = tenant.ShowEquipmentPhotoInPublicPortal && !string.IsNullOrWhiteSpace(equipment.PhotoPath),
            CompanyName = tenant.ShowCompanyInfoInPublicPortal ? tenant.CommercialName : null,
            CompanyPhone = tenant.ShowCompanyInfoInPublicPortal ? tenant.Phone : null,
            CompanyEmail = tenant.ShowCompanyInfoInPublicPortal ? tenant.Email : null,
            ShowWarranty = tenant.ShowWarrantyInPublicPortal,
            ShowMaintenanceHistory = tenant.ShowMaintenanceHistoryInPublicPortal,
            ShowLastMaintenance = tenant.ShowLastMaintenanceInPublicPortal,
            ShowNextMaintenance = tenant.ShowNextMaintenanceInPublicPortal
        };

        return Result<PublicEquipmentPassportDto>.Success(dto);
    }
}
