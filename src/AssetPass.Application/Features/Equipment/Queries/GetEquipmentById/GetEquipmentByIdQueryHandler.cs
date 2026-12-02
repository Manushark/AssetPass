using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Equipment.Queries.GetEquipmentById;

public sealed class GetEquipmentByIdQueryHandler
{
    private readonly IApplicationDbContext _db;

    public GetEquipmentByIdQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Result<EquipmentDetailDto>> HandleAsync(
        Guid equipmentId,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var equipment = await _db.Equipment
            .AsNoTracking()
            .Include(e => e.Client)
            .Include(e => e.Establishment)
            .Include(e => e.Category)
            .Where(e => e.Id == equipmentId && e.TenantId == tenantId)
            .Select(e => new EquipmentDetailDto
            {
                Id = e.Id,
                PublicId = e.PublicId,
                IsPublicLinkActive = e.IsPublicLinkActive,
                Name = e.Name,
                Brand = e.Brand,
                Model = e.Model,
                SerialNumber = e.SerialNumber,
                Description = e.Description,
                Status = e.Status.ToString(),
                InstallationDate = e.InstallationDate,
                AcquisitionDate = e.AcquisitionDate,
                PhotoPath = e.PhotoPath,
                ClientId = e.ClientId,
                ClientName = e.Client.Name,
                EstablishmentId = e.EstablishmentId,
                EstablishmentName = e.Establishment != null ? e.Establishment.Name : null,
                CategoryId = e.CategoryId,
                CategoryName = e.Category.Name,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt
            })
            .FirstOrDefaultAsync(ct);

        if (equipment is null)
            return Result<EquipmentDetailDto>.NotFound("Equipo no encontrado.");

        return Result<EquipmentDetailDto>.Success(equipment);
    }
}
