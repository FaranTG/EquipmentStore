using EquipmentStore.Shared.DTOs.Country;
using FluentValidation;

namespace EquipmentStore.Shared.Validators.Country;

public class CountrySaveValidator : AbstractValidator<CountrySave>
{
    public CountrySaveValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название страны обязательно")
            .MaximumLength(100).WithMessage("Максимум 100 символов");
    }
}