using EquipmentStore.Shared.Responses;
using FluentValidation;
using FluentValidation.Results;

namespace EquipmentStore.Api.Filters;

public class ValidationFilter<TRequest> : IEndpointFilter where TRequest : class
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        IValidator<TRequest>? validator = context.HttpContext.RequestServices.GetService<IValidator<TRequest>>();
        if (validator is null)
        {
            return await next(context);
        }

        TRequest? request = context.Arguments.OfType<TRequest>().FirstOrDefault();
        if (request is null)
        {
            return TypedResults.BadRequest(ApiResponse.Fail("Некорректные данные запроса"));
        }

        ValidationResult validationResult = await validator.ValidateAsync(request, context.HttpContext.RequestAborted);
        if (!validationResult.IsValid)
        {
            string errorMessage = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return TypedResults.BadRequest(ApiResponse.Fail(errorMessage));
        }

        return await next(context);
    }
}