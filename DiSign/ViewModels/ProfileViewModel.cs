using DiSign.Services;

namespace DiSign.ViewModels;

public class ProfileViewModel : BaseViewModel
{
    private readonly AppDataService _dataService =
        AppDataService.Instance;

    private string _username = "Usuario";

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public Command LoadProfileCommand { get; }

    public ProfileViewModel()
    {
        LoadProfileCommand = new Command(
            async () => await LoadProfileAsync()
        );
    }

    public async Task LoadProfileAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = "";

        try
        {
            var user =
                await _dataService.GetCurrentUserAsync();

            Username = user?.Username ?? "Usuario";
        }
        catch (Exception ex)
        {
            ErrorMessage =
                "No se pudo cargar el perfil: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}