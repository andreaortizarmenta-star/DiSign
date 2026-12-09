using DiSign.Services;

namespace DiSign.ViewModels;

public class WelcomeViewModel : BaseViewModel
{
    private readonly AppDataService _dataService =
        AppDataService.Instance;

    private bool _hasActiveSession;

    public bool HasActiveSession
    {
        get => _hasActiveSession;
        set => SetProperty(ref _hasActiveSession, value);
    }

    public Command CheckSessionCommand { get; }

    public WelcomeViewModel()
    {
        CheckSessionCommand = new Command(
            async () => await CheckSessionAsync()
        );
    }

    public async Task CheckSessionAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = "";

        try
        {
            await _dataService.InitializeAsync();

            var user =
                await _dataService.GetCurrentUserAsync();

            HasActiveSession = user != null;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            HasActiveSession = false;
        }
        finally
        {
            IsBusy = false;
        }
    }
}