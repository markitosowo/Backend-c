using System;
using Backend.DTOs;
using FluentValidation;

namespace Backend.Validators;

public class SupplierUpdateValidator  : AbstractValidator<SupplierUpdateDto>
{

  public SupplierUpdateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre es obligatorio");
        RuleFor(x => x.Name).Length(2, 50).WithMessage("El nombre debe medir de 2 a 50 caracteres");
        RuleFor(x => x.Country).NotEmpty().WithMessage("El pais es obligatorio");
        RuleFor(x => x.Country).Length(2, 50).WithMessage("El bombre del pais debe medir de 2 a 50 caracteres");
        RuleFor(x => x.Phone).NotEmpty().WithMessage("El telefono debe ser obligatorio");
        RuleFor(x => x.Phone).LessThanOrEqualTo(15).GreaterThanOrEqualTo(7).WithMessage("El telefono debe tener de 7 a 15 caracteres");

    }

}
