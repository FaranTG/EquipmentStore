using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace EquipmentStore.Frontend.Validation;

public class FormValidator : ComponentBase, IDisposable
{
    private ValidationMessageStore? _messageStore;

    [CascadingParameter]
    private EditContext? CurrentEditContext { get; set; }

    [Inject]
    private IServiceProvider ServiceProvider { get; set; } = default!;

    protected override void OnInitialized()
    {
        if (CurrentEditContext is null)
        {
            throw new InvalidOperationException($"{nameof(FormValidator)} должен использоваться внутри EditForm.");
        }

        _messageStore = new ValidationMessageStore(CurrentEditContext);
        CurrentEditContext.OnValidationRequested += OnValidationRequested;
        CurrentEditContext.OnFieldChanged += OnFieldChanged;
    }

    private void OnValidationRequested(object? sender, ValidationRequestedEventArgs e)
    {
        if (CurrentEditContext is null || _messageStore is null)
        {
            return;
        }

        _messageStore.Clear();
        ValidateModel(CurrentEditContext.Model);
        CurrentEditContext.NotifyValidationStateChanged();
    }

    private void OnFieldChanged(object? sender, FieldChangedEventArgs e)
    {
        if (CurrentEditContext is null || _messageStore is null)
        {
            return;
        }

        _messageStore.Clear(e.FieldIdentifier);
        ValidateModel(CurrentEditContext.Model, e.FieldIdentifier.FieldName);
        CurrentEditContext.NotifyValidationStateChanged();
    }

    private void ValidateModel(object model, string? propertyName = null)
    {
        Type validatorType = typeof(IValidator<>).MakeGenericType(model.GetType());
        if (ServiceProvider.GetService(validatorType) is not IValidator validator)
        {
            return;
        }

        IValidationContext context = new ValidationContext<object>(model);
        ValidationResult result = validator.Validate(context);

        foreach (ValidationFailure error in result.Errors)
        {
            if (propertyName is null || error.PropertyName == propertyName)
            {
                _messageStore?.Add(new FieldIdentifier(model, error.PropertyName), error.ErrorMessage);
            }
        }
    }

    public void Dispose()
    {
        if (CurrentEditContext is not null)
        {
            CurrentEditContext.OnValidationRequested -= OnValidationRequested;
            CurrentEditContext.OnFieldChanged -= OnFieldChanged;
        }
    }
}