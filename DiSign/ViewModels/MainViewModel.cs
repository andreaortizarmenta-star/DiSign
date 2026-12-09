namespace DiSign.ViewModels;

public class MainViewModel : BaseViewModel
{
    private int _selectedTabIndex;

    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set => SetProperty(ref _selectedTabIndex, value);
    }

    public Command SelectTabCommand { get; }

    public MainViewModel()
    {
        SelectTabCommand = new Command(
            parameter =>
            {
                if (parameter == null)
                    return;

                if (int.TryParse(
                    parameter.ToString(),
                    out int index))
                {
                    if (index >= 0 && index < 4)
                    {
                        SelectedTabIndex = index;
                    }
                }
            }
        );
    }
}