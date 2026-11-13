using System;
using Backend.DTOs;
using FluentValidation;

namespace Backend.Validators;

public class SaleInsertValidator : AbstractValidator<SaleInsertDto>
{
    public SaleInsertValidator()
    {
        RuleFor(x => x.Quantity).NotEmpty().WithMessage("La antidad es obligatoria");
        RuleFor(x => x.Quantity).GreaterThanOrEqualTo(1).WithMessage("La cantidad no puede ser menor a 1");
        RuleFor(x => x.UnitPrice).NotEmpty().WithMessage("El precio unitario es obligatorio");
        RuleFor(x => x.SaleDate).NotEmpty().WithMessage("La fecha es obligatorio");
        RuleFor(x => x.ClientName).NotEmpty().WithMessage("El nombre del cliente es obligatorio");
    }
}
