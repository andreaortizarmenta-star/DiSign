using DiSign.Services;

namespace DiSign.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly AppDataService _dataService =
        AppDataService.Instance;

    private string _username = "";

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    private string _password = "";

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    private string _confirmation = "";

    public string Confirmation
    {
        get => _confirmation;
        set => SetProperty(ref _confirmation, value);
    }

    private string _message = "";

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    private bool _registrationSucceeded;

    public bool RegistrationSucceeded
    {
        get => _registrationSucceeded;
        set => SetProperty(ref _registrationSucceeded, value);
    }

    public Command RegisterCommand { get; }

    public RegisterViewModel()
    {
        RegisterCommand = new Command(
            async () => await RegisterAsync()
        );
    }

    public async Task<bool> RegisterAsync()
    {
        if (IsBusy)
            return false;

        RegistrationSucceeded = false;
        Message = "";

        if (string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(Password) ||
            string.IsNullOrWhiteSpace(Confirmation))
        {
            Message = "Completa todos los campos.";
            return false;
        }

        IsBusy = true;

        try
        {
            var result = await _dataService.RegisterAsync(
                Username,
                Password,
                Confirmation
            );

            Message = result.Message;

            RegistrationSucceeded = result.Success;

            return result.Success;
        }
        catch (Exception ex)
        {
            Message = "No se pudo crear la cuenta: " + ex.Message;

            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }
}