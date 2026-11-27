using System;

using Backend.DTOs;
using FluentValidation;

namespace Backend.Validators;

public class LoginValidator : AbstractValidator<LoginDto>
{

    public LoginValidator()
    {
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio");
        RuleFor(x => x.Password).NotEmpty().WithMessage("La contraseña es obligatoria");
    }

}
