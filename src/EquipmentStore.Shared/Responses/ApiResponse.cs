namespace EquipmentStore.Shared.Responses;

public record ApiResponse(string? ErrorMessage)
{
    public bool IsSuccess => ErrorMessage is null;
    public bool IsFailure => !IsSuccess;

    public static ApiResponse Success() => new(ErrorMessage: null);

    public static ApiResponse Fail(string errorMessage) => new(errorMessage);
}

public record ApiResponse<TData>(TData? Data, string? ErrorMessage)
    : ApiResponse(ErrorMessage)
{
    public static ApiResponse<TData> Success(TData data) => new(data, null);

    public static new ApiResponse<TData> Fail(string errorMessage) => new(default, errorMessage);
}