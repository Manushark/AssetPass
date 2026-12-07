using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.Equipment.Commands.UpdateEquipment;

public sealed class UpdateEquipmentCommandHandler
{
    private readonly IApplicationDbContext _db;
    private readonly IValidator<UpdateEquipmentCommand> _validator;

    public UpdateEquipmentCommandHandler(
        IApplicationDbContext db,
        IValidator<UpdateEquipmentCommand> validator)
    {
        _db = db;
        _validator = validator;
    }

    public async Task<Result> HandleAsync(
        UpdateEquipmentCommand command,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var valResult = await _validator.ValidateAsync(command, ct);
        if (!valResult.IsValid)
            return Result.Failure(valResult.Errors.Select(e => e.ErrorMessage).ToArray());

        var equipment = await _db.Equipment
            .FirstOrDefaultAsync(e => e.Id == command.Id && e.TenantId == tenantId, ct);

        if (equipment is null)
            return Result.NotFound("Equipo no encontrado.");

        if (equipment.ClientId != command.ClientId)
        {
            var clientExists = await _db.Clients
                .AnyAsync(c => c.Id == command.ClientId && c.TenantId == tenantId, ct);
            if (!clientExists)
                return Result.NotFound("El cliente especificado no existe en la empresa.");

            equipment.ClientId = command.ClientId;
        }

        if (equipment.CategoryId != command.CategoryId)
        {
            var categoryExists = await _db.EquipmentCategories
                .AnyAsync(c => c.Id == command.CategoryId && c.TenantId == tenantId && c.IsActive, ct);
            if (!categoryExists)
                return Result.NotFound("Categoría de equipo no encontrada o inactiva.");

            equipment.CategoryId = command.CategoryId;
        }

        if (command.EstablishmentId.HasValue)
        {
            var establishmentValid = await _db.Establishments
                .AnyAsync(e => e.Id == command.EstablishmentId.Value
                    && e.ClientId == command.ClientId
                    && e.TenantId == tenantId, ct);
            if (!establishmentValid)
                return Result.NotFound("El establecimiento especificado no pertenece al cliente o no existe.");
        }

        equipment.EstablishmentId = command.EstablishmentId;
        equipment.Name = command.Name.Trim();
        equipment.Brand = command.Brand?.Trim();
        equipment.Model = command.Model?.Trim();
        equipment.SerialNumber = command.SerialNumber?.Trim();
        equipment.Description = command.Description?.Trim();
        equipment.Status = command.Status;
        equipment.InstallationDate = command.InstallationDate;
        equipment.AcquisitionDate = command.AcquisitionDate;
        equipment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
