using EquipmentStore.Shared.DTOs.Filter;
using FluentValidation;

namespace EquipmentStore.Shared.Validators.Filter;

public class EquipmentFilterValidator : AbstractValidator<EquipmentFilter>
{
    public EquipmentFilterValidator()
    {
        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0).When(x => x.MinPrice.HasValue)
            .WithMessage("Минимальная цена не может быть отрицательной");

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0).When(x => x.MaxPrice.HasValue)
            .WithMessage("Максимальная цена не может быть отрицательной");

        RuleFor(x => x)
            .Must(x => !x.MinPrice.HasValue || !x.MaxPrice.HasValue || x.MinPrice <= x.MaxPrice)
            .WithMessage("Минимальная цена не может превышать максимальную");
    }
}