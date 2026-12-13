using EquipmentStore.Shared.Responses;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EquipmentStore.Api.Endpoints.Common;

public static class EndpointExtensions
{
    public static Results<Ok<ApiResponse>, BadRequest<ApiResponse>> ToHttpResult(this ApiResponse response) =>
        response.IsSuccess
            ? TypedResults.Ok(response)
            : TypedResults.BadRequest(response);

    public static Results<Ok<ApiResponse<T>>, BadRequest<ApiResponse<T>>> ToHttpResult<T>(this ApiResponse<T> response) =>
        response.IsSuccess
            ? TypedResults.Ok(response)
            : TypedResults.BadRequest(response);
}