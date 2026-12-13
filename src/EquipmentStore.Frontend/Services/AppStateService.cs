namespace EquipmentStore.Frontend.Services;

public class AppStateService
{
    private const string DefaultLoadingText = "Загрузка...";

    public event Action<string>? OnShowError;
    public event Action<string>? OnShowSuccess;
    public event Action? OnToggleLoader;

    public string? LoadingText { get; private set; }
    public bool IsLoading => !string.IsNullOrWhiteSpace(LoadingText);

    public void ShowError(string errorText) =>
        OnShowError?.Invoke(errorText);

    public void ShowSuccess(string successText) =>
        OnShowSuccess?.Invoke(successText);

    public void ShowLoader(string loadingText = DefaultLoadingText)
    {
        LoadingText = loadingText;
        OnToggleLoader?.Invoke();
    }

    public void HideLoader()
    {
        LoadingText = null;
        OnToggleLoader?.Invoke();
    }
}