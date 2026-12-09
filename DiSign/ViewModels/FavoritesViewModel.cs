using System.Collections.ObjectModel;
using DiSign.Models;
using DiSign.Services;

namespace DiSign.ViewModels;

public class FavoritesViewModel : BaseViewModel
{
    private readonly AppDataService _dataService =
        AppDataService.Instance;

    public ObservableCollection<DictionaryEntry> Favorites { get; }
        = new();

    private bool _isEmpty = true;

    public bool IsEmpty
    {
        get => _isEmpty;
        set => SetProperty(ref _isEmpty, value);
    }

    private DictionaryEntry? _selectedFavorite;

    public DictionaryEntry? SelectedFavorite
    {
        get => _selectedFavorite;
        set => SetProperty(ref _selectedFavorite, value);
    }

    public Command LoadFavoritesCommand { get; }

    public Command SelectFavoriteCommand { get; }

    public FavoritesViewModel()
    {
        LoadFavoritesCommand = new Command(
            async () => await LoadFavoritesAsync()
        );

        SelectFavoriteCommand = new Command(
            parameter =>
            {
                if (parameter is DictionaryEntry entry)
                {
                    SelectedFavorite = entry;
                }
            }
        );
    }

    public async Task LoadFavoritesAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = "";

        try
        {
            var entries =
                await _dataService.GetFavoriteEntriesAsync();

            Favorites.Clear();

            foreach (var entry in entries)
            {
                Favorites.Add(entry);
            }

            IsEmpty = Favorites.Count == 0;
        }
        catch (Exception ex)
        {
            ErrorMessage = "No se pudieron cargar los favoritos: " +
                           ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void ClearSelection()
    {
        SelectedFavorite = null;
    }
}