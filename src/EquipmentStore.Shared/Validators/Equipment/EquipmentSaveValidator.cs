using EquipmentStore.Shared.DTOs.Equipment;
using FluentValidation;

namespace EquipmentStore.Shared.Validators.Equipment;

public class EquipmentSaveValidator : AbstractValidator<EquipmentSave>
{
    public EquipmentSaveValidator()
    {
        RuleFor(x => x.EquipmentTypeId)
            .GreaterThan(0).WithMessage("Выберите тип техники");

        RuleFor(x => x.EquipmentManufacturerId)
            .GreaterThan(0).WithMessage("Выберите производителя");

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Модель обязательна")
            .MaximumLength(150).WithMessage("Максимум 150 символов");

        RuleFor(x => x.SupplyCountryId)
            .GreaterThan(0).WithMessage("Выберите страну поставки");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Цена должна быть больше 0")
            .LessThanOrEqualTo(100_000_000).WithMessage("Слишком большая цена");

        RuleFor(x => x.PhotoLink)
            .MaximumLength(500).WithMessage("Слишком длинная ссылка на фото");
    }
}