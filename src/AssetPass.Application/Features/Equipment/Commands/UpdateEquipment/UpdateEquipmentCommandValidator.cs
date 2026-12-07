using FluentValidation;

namespace AssetPass.Application.Features.Equipment.Commands.UpdateEquipment;

public sealed class UpdateEquipmentCommandValidator : AbstractValidator<UpdateEquipmentCommand>
{
    public UpdateEquipmentCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID del equipo es obligatorio.");

        RuleFor(x => x.ClientId)
            .NotEmpty().WithMessage("El ID del cliente es obligatorio.");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("La categoría del equipo es obligatoria.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del equipo es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede superar los 200 caracteres.");

        RuleFor(x => x.Brand)
            .MaximumLength(100).WithMessage("La marca no puede superar los 100 caracteres.");

        RuleFor(x => x.Model)
            .MaximumLength(100).WithMessage("El modelo no puede superar los 100 caracteres.");

        RuleFor(x => x.SerialNumber)
            .MaximumLength(100).WithMessage("El número de serie no puede superar los 100 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("La descripción no puede superar los 2000 caracteres.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("El estado del equipo no es válido.");
    }
}
