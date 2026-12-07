using FluentValidation;

namespace AssetPass.Application.Features.ServiceOrders.Commands.CreateServiceOrder;

public sealed class CreateServiceOrderCommandValidator : AbstractValidator<CreateServiceOrderCommand>
{
    public CreateServiceOrderCommandValidator()
    {
        RuleFor(x => x.EquipmentId)
            .NotEmpty().WithMessage("El ID del equipo es obligatorio.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título de la orden es obligatorio.")
            .MaximumLength(200).WithMessage("El título no puede superar los 200 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("La descripción no puede superar los 2000 caracteres.");

        RuleFor(x => x.ServiceType)
            .IsInEnum().WithMessage("El tipo de servicio no es válido.");
    }
}
