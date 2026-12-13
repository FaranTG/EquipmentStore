using EquipmentStore.Frontend.Services;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Frontend.Extensions;

public static class PageRequestExtensions
{
    public static async Task<bool> ExecuteAsync(
        this AppStateService appState,
        Func<Task<ApiResponse>> action,
        string? successMessage = null,
        string loadingText = "Загрузка...")
    {
        appState.ShowLoader(loadingText);
        try
        {
            ApiResponse response = await action();
            if (!response.IsSuccess)
            {
                appState.ShowError(response.ErrorMessage ?? "Ошибка выполнения операции");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(successMessage))
            {
                appState.ShowSuccess(successMessage);
            }

            return true;
        }
        finally
        {
            appState.HideLoader();
        }
    }

    public static async Task<T?> ExecuteAsync<T>(
        this AppStateService appState,
        Func<Task<ApiResponse<T>>> action,
        string? successMessage = null,
        string loadingText = "Загрузка...")
    {
        appState.ShowLoader(loadingText);
        try
        {
            ApiResponse<T> response = await action();
            if (!response.IsSuccess)
            {
                appState.ShowError(response.ErrorMessage ?? "Ошибка загрузки данных");
                return default;
            }

            if (!string.IsNullOrWhiteSpace(successMessage))
            {
                appState.ShowSuccess(successMessage);
            }

            return response.Data;
        }
        finally
        {
            appState.HideLoader();
        }
    }
}