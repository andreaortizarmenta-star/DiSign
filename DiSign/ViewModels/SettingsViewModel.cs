using DiSign.Services;
using Microsoft.Maui.Storage;

namespace DiSign.ViewModels;

public class SettingsViewModel : BaseViewModel
{
    private readonly AppDataService _dataService =
        AppDataService.Instance;

    private bool _isDarkMode = Ui.IsDark;

    public bool IsDarkMode
    {
        get => _isDarkMode;
        set => SetProperty(ref _isDarkMode, value);
    }

    private bool _resetCompleted;

    public bool ResetCompleted
    {
        get => _resetCompleted;
        set => SetProperty(ref _resetCompleted, value);
    }

    private string _message = "";

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public Command ChangeThemeCommand { get; }

    public Command ResetProgressCommand { get; }

    public SettingsViewModel()
    {
        ChangeThemeCommand = new Command(
            parameter =>
            {
                if (parameter is bool value)
                {
                    ChangeTheme(value);
                }
            }
        );

        ResetProgressCommand = new Command(
            async () => await ResetProgressAsync()
        );
    }

    public void ChangeTheme(bool isDark)
    {
        IsDarkMode = isDark;

        Preferences.Default.Set(
            Ui.DarkModeKey,
            isDark
        );

        if (Application.Current != null)
        {
            Application.Current.UserAppTheme =
                isDark ? AppTheme.Dark : AppTheme.Light;
        }
    }

    public async Task ResetProgressAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;

        ResetCompleted = false;

        Message = "";

        try
        {
            await _dataService.ResetProgressAsync();

            ResetCompleted = true;

            Message = "Tus estadísticas se reiniciaron correctamente.";
        }
        catch (Exception ex)
        {
            Message =
                "No se pudieron restablecer las estadísticas: " +
                ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}