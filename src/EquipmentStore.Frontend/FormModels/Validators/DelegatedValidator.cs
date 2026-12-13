using FluentValidation;
using FluentValidation.Results;

namespace EquipmentStore.Frontend.FormModels.Validators;

public abstract class DelegatedValidator<TForm, TRequest>(
    IValidator<TRequest> innerValidator,
    Func<TForm, TRequest> mapper) : AbstractValidator<TForm>
{
    public override ValidationResult Validate(ValidationContext<TForm> context)
    {
        TRequest request = mapper(context.InstanceToValidate);
        return innerValidator.Validate(request);
    }

    public override Task<ValidationResult> ValidateAsync(
        ValidationContext<TForm> context,
        CancellationToken cancellation = default)
    {
        TRequest request = mapper(context.InstanceToValidate);
        return innerValidator.ValidateAsync(request, cancellation);
    }
}