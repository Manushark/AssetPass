using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.EquipmentCategories.Commands.UpdateEquipmentCategory;

public sealed class UpdateEquipmentCategoryCommandHandler
{
    private readonly IApplicationDbContext _db;
    private readonly IValidator<UpdateEquipmentCategoryCommand> _validator;

    public UpdateEquipmentCategoryCommandHandler(
        IApplicationDbContext db,
        IValidator<UpdateEquipmentCategoryCommand> validator)
    {
        _db = db;
        _validator = validator;
    }

    public async Task<Result> HandleAsync(
        UpdateEquipmentCategoryCommand command,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var valResult = await _validator.ValidateAsync(command, ct);
        if (!valResult.IsValid)
            return Result.Failure(valResult.Errors.Select(e => e.ErrorMessage).ToArray());

        var category = await _db.EquipmentCategories
            .FirstOrDefaultAsync(c => c.Id == command.Id && c.TenantId == tenantId, ct);

        if (category is null)
            return Result.NotFound("Categoría de equipo no encontrada.");

        var normalizedName = command.Name.Trim();
        var duplicateExists = await _db.EquipmentCategories
            .AnyAsync(c => c.TenantId == tenantId && c.Id != command.Id && c.Name.ToLower() == normalizedName.ToLower(), ct);

        if (duplicateExists)
            return Result.Failure("Ya existe otra categoría con ese nombre en la empresa.");

        category.Name = normalizedName;
        category.Description = command.Description?.Trim();
        category.Icon = command.Icon?.Trim();
        category.DisplayOrder = command.DisplayOrder;
        category.IsDefault = command.IsDefault;
        category.IsActive = command.IsActive;
        category.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
