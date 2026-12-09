using System.Collections.ObjectModel;
using DiSign.Models;
using DiSign.Services;

namespace DiSign.ViewModels;

public class DictionaryViewModel : BaseViewModel
{
    private readonly AppDataService _dataService =
        AppDataService.Instance;

    public ObservableCollection<DictionaryEntry> Entries { get; }
        = new();

    private string _searchText = "";

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    private string _selectedCategory = "Todas";

    public string SelectedCategory
    {
        get => _selectedCategory;
        set => SetProperty(ref _selectedCategory, value);
    }

    private DictionaryEntry? _selectedEntry;

    public DictionaryEntry? SelectedEntry
    {
        get => _selectedEntry;
        set => SetProperty(ref _selectedEntry, value);
    }

    public Command LoadEntriesCommand { get; }

    public Command SearchCommand { get; }

    public Command SelectCategoryCommand { get; }

    public Command SelectEntryCommand { get; }

    public DictionaryViewModel()
    {
        LoadEntriesCommand = new Command(
            async () => await LoadEntriesAsync()
        );

        SearchCommand = new Command(
            async () => await LoadEntriesAsync()
        );

        SelectCategoryCommand = new Command(
            async parameter =>
            {
                if (parameter is string category)
                {
                    SelectedCategory = category;

                    await LoadEntriesAsync();
                }
            }
        );

        SelectEntryCommand = new Command(
            parameter =>
            {
                if (parameter is DictionaryEntry entry)
                {
                    SelectedEntry = entry;
                }
            }
        );
    }

    public async Task LoadEntriesAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = "";

        try
        {
            var entries = await _dataService.GetEntriesAsync(
                SelectedCategory,
                SearchText
            );

            Entries.Clear();

            foreach (var entry in entries)
            {
                Entries.Add(entry);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "No se pudo cargar el diccionario: " +
                           ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void ClearSelection()
    {
        SelectedEntry = null;
    }
}