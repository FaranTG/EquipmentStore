using EquipmentStore.Shared.Responses;
using Microsoft.AspNetCore.Diagnostics;

namespace EquipmentStore.Api.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Необработанная ошибка при обработке запроса {Path}", httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        ApiResponse response = ApiResponse.Fail("Произошла внутренняя ошибка сервера");
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}