using Backend.DTOs;
using FluentValidation;

namespace Backend.Validators;

public class InventoryUpdateValidator : AbstractValidator<InventoryUpdateDto>
{
    public InventoryUpdateValidator()
    {
        RuleFor(x => x.InventoryId).NotEmpty().WithMessage("El identificador de inventario es obligatorio");
        RuleFor(x => x.BeerId).NotEmpty().WithMessage("La cerveza es obligatoria");
        RuleFor(x => x.Quantity).NotEmpty().WithMessage("La cantidad es obligatoria");
        RuleFor(x => x.BatchNum).NotEmpty().WithMessage("El numero de lote es obligatorio");
        RuleFor(x => x.ProductionDate).NotEmpty().WithMessage("La fecha de produccion es obligatoria");
        RuleFor(x => x.StorageSection).NotEmpty().WithMessage("La seccion de almacen es obligatoria")
            .MaximumLength(100).WithMessage("La seccion de almacen no puede superar los 100 caracteres");
        RuleFor(x => x.PurchasePrice).NotEmpty().WithMessage("El precio de compra es obligatorio");
        RuleFor(x => x.BestBeforeDate).NotEmpty().WithMessage("La fecha de consumo es obligatoria");
    }
}