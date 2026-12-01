using AssetPass.Application.Common;
using AssetPass.Application.Interfaces;
using AssetPass.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace AssetPass.Application.Features.EquipmentCategories.Commands.CreateEquipmentCategory;

public sealed class CreateEquipmentCategoryCommandHandler
{
    private readonly IApplicationDbContext _db;
    private readonly IValidator<CreateEquipmentCategoryCommand> _validator;

    public CreateEquipmentCategoryCommandHandler(
        IApplicationDbContext db,
        IValidator<CreateEquipmentCategoryCommand> validator)
    {
        _db = db;
        _validator = validator;
    }

    public async Task<Result<Guid>> HandleAsync(
        CreateEquipmentCategoryCommand command,
        Guid tenantId,
        CancellationToken ct = default)
    {
        var valResult = await _validator.ValidateAsync(command, ct);
        if (!valResult.IsValid)
            return Result<Guid>.Failure(valResult.Errors.Select(e => e.ErrorMessage).ToArray());

        var normalizedName = command.Name.Trim();
        var duplicateExists = await _db.EquipmentCategories
            .AnyAsync(c => c.TenantId == tenantId && c.Name.ToLower() == normalizedName.ToLower(), ct);

        if (duplicateExists)
            return Result<Guid>.Failure("Ya existe una categoría con ese nombre en la empresa.");

        var category = new EquipmentCategory
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = normalizedName,
            Description = command.Description?.Trim(),
            Icon = command.Icon?.Trim(),
            DisplayOrder = command.DisplayOrder,
            IsDefault = command.IsDefault,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.EquipmentCategories.Add(category);
        await _db.SaveChangesAsync(ct);

        return Result<Guid>.Success(category.Id);
    }
}
