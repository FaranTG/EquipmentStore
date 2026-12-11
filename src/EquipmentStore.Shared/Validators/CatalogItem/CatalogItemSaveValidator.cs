using EquipmentStore.Shared.DTOs.CatalogItem;
using FluentValidation;

namespace EquipmentStore.Shared.Validators.CatalogItem;

public class CatalogItemSaveValidator : AbstractValidator<CatalogItemSave>
{
    public CatalogItemSaveValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Наименование обязательно")
            .MaximumLength(100).WithMessage("Максимум 100 символов");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Максимум 500 символов");
    }
}