using FluentValidation;

namespace AssetPass.Application.Features.EquipmentCategories.Commands.UpdateEquipmentCategory;

public sealed class UpdateEquipmentCategoryCommandValidator : AbstractValidator<UpdateEquipmentCategoryCommand>
{
    public UpdateEquipmentCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID de la categoría es obligatorio.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la categoría es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("La descripción no puede superar los 500 caracteres.");

        RuleFor(x => x.Icon)
            .MaximumLength(50).WithMessage("El ícono no puede superar los 50 caracteres.");

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0).WithMessage("El orden de visualización no puede ser negativo.");
    }
}
