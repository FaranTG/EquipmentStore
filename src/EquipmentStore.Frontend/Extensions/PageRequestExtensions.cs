using EquipmentStore.Frontend.Services;
using EquipmentStore.Shared.Responses;

namespace EquipmentStore.Frontend.Extensions;

public static class PageRequestExtensions
{
    public static async Task<bool> HandleRequestAsync(
        this Task<ApiResponse> responseTask,
        AppStateService appState,
        string loadingText = "Загрузка...",
        string? successMessage = null)
    {
        appState.ShowLoader(loadingText);
        try
        {
            ApiResponse response = await responseTask;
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

    public static async Task<T?> HandleRequestAsync<T>(
        this Task<ApiResponse<T>> responseTask,
        AppStateService appState,
        string loadingText = "Загрузка...",
        string? successMessage = null)
    {
        appState.ShowLoader(loadingText);
        try
        {
            ApiResponse<T> response = await responseTask;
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