using EquipmentStore.Shared.DTOs.Filter;
using FluentValidation;

namespace EquipmentStore.Shared.Validators.Filter;

public class PaginationFilterValidator : AbstractValidator<PaginationFilter>
{
    public PaginationFilterValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("Номер страницы должен быть >= 1");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Размер страницы должен быть от 1 до 100");
    }
}