using DiSign.Services;

namespace DiSign.ViewModels;

public class ProgressViewModel : BaseViewModel
{
    private readonly AppDataService _dataService =
        AppDataService.Instance;

    private int _studiedCount;

    public int StudiedCount
    {
        get => _studiedCount;
        set => SetProperty(ref _studiedCount, value);
    }

    private int _learnedCount;

    public int LearnedCount
    {
        get => _learnedCount;
        set => SetProperty(ref _learnedCount, value);
    }

    private int _favoritesCount;

    public int FavoritesCount
    {
        get => _favoritesCount;
        set => SetProperty(ref _favoritesCount, value);
    }

    private int _testsCount;

    public int TestsCount
    {
        get => _testsCount;
        set => SetProperty(ref _testsCount, value);
    }

    private int _correctAnswers;

    public int CorrectAnswers
    {
        get => _correctAnswers;
        set => SetProperty(ref _correctAnswers, value);
    }

    private int _wrongAnswers;

    public int WrongAnswers
    {
        get => _wrongAnswers;
        set => SetProperty(ref _wrongAnswers, value);
    }

    private int _points;

    public int Points
    {
        get => _points;
        set => SetProperty(ref _points, value);
    }

    private int _perfectTests;

    public int PerfectTests
    {
        get => _perfectTests;
        set => SetProperty(ref _perfectTests, value);
    }

    public Command LoadProgressCommand { get; }

    public ProgressViewModel()
    {
        LoadProgressCommand = new Command(
            async () => await LoadProgressAsync()
        );
    }

    public async Task LoadProgressAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = "";

        try
        {
            var user =
                await _dataService.GetCurrentUserAsync();

            StudiedCount = user?.StudiedCount ?? 0;

            LearnedCount = user?.LearnedCount ?? 0;

            var favorites =
                await _dataService.GetFavoriteEntriesAsync();

            FavoritesCount = favorites.Count;

            var summary =
                await _dataService.GetPracticeSummaryAsync();

            TestsCount = summary.Tests;

            CorrectAnswers = summary.Correct;

            WrongAnswers = summary.Wrong;

            Points = summary.Points;

            PerfectTests = summary.Perfect;
        }
        catch (Exception ex)
        {
            ErrorMessage =
                "No se pudo cargar el progreso: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}