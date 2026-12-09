using DiSign.Models;
using DiSign.Services;

namespace DiSign.ViewModels;

public class EntryDetailViewModel : BaseViewModel
{
    private readonly AppDataService _dataService =
        AppDataService.Instance;

    public DictionaryEntry Entry { get; }

    private bool _isFavorite;

    public bool IsFavorite
    {
        get => _isFavorite;

        set
        {
            if (SetProperty(ref _isFavorite, value))
            {
                OnPropertyChanged(nameof(FavoriteButtonText));
            }
        }
    }

    public string FavoriteButtonText =>
        IsFavorite
            ? "♥  Quitar de favoritos"
            : "♡  Agregar a favoritos";

    public Command LoadFavoriteCommand { get; }

    public Command ToggleFavoriteCommand { get; }

    public EntryDetailViewModel(DictionaryEntry entry)
    {
        Entry = entry;

        LoadFavoriteCommand = new Command(
            async () => await LoadFavoriteAsync()
        );

        ToggleFavoriteCommand = new Command(
            async () => await ToggleFavoriteAsync()
        );
    }

    public async Task LoadFavoriteAsync()
    {
        try
        {
            IsBusy = true;

            IsFavorite = await _dataService.IsFavoriteAsync(
                Entry.Id
            );
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task ToggleFavoriteAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;

            IsFavorite = await _dataService.ToggleFavoriteAsync(
                Entry.Id
            );
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}