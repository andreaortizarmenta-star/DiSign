using DiSign.Services;

namespace DiSign.ViewModels;

public class LoginViewModel : BaseViewModel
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

    private string _message = "";

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    private bool _loginSucceeded;

    public bool LoginSucceeded
    {
        get => _loginSucceeded;
        set => SetProperty(ref _loginSucceeded, value);
    }

    public Command LoginCommand { get; }

    public LoginViewModel()
    {
        LoginCommand = new Command(
            async () => await LoginAsync()
        );
    }

    public async Task<bool> LoginAsync()
    {
        if (IsBusy)
            return false;

        LoginSucceeded = false;
        Message = "";

        if (string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(Password))
        {
            Message = "Escribe tu usuario y contraseña.";
            return false;
        }

        IsBusy = true;

        try
        {
            var result = await _dataService.LoginAsync(
                Username,
                Password
            );

            Message = result.Message;

            LoginSucceeded = result.Success;

            return result.Success;
        }
        catch (Exception ex)
        {
            Message = "No se pudo iniciar sesión: " + ex.Message;

            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }
}