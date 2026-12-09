using DiSign.Models;
using DiSign.Services;
using DiSign.ViewModels;
using Microsoft.Maui.Controls.Shapes;

namespace DiSign;

public class DictionaryPage : ContentPage, IRefreshableTab
{
    private readonly DictionaryViewModel _viewModel = new();

    private readonly SearchBar _search = new()
    {
        Placeholder = "Buscar palabra o letra...",
        BackgroundColor = Colors.Transparent,
        TextColor = Ui.Ink,
        PlaceholderColor = Ui.Muted
    };

    private readonly CollectionView _collection = new()
    {
        SelectionMode = SelectionMode.Single,

        ItemsLayout = new GridItemsLayout(
            2,
            ItemsLayoutOrientation.Vertical)
        {
            HorizontalItemSpacing = 12,
            VerticalItemSpacing = 12
        },

        ItemSizingStrategy =
            ItemSizingStrategy.MeasureAllItems,

        Margin = new Thickness(14, 8)
    };

    private readonly HorizontalStackLayout _chips =
        new() { Spacing = 8 };

    public DictionaryPage()
    {
        BindingContext = _viewModel;

        Title = "Diccionario";

        BackgroundColor = Ui.Background;

        _collection.ItemTemplate = CreateEntryTemplate();

        _collection.ItemsSource = _viewModel.Entries;

        _collection.SelectionChanged += OnSelectionChanged;

        _search.SetBinding(
            SearchBar.TextProperty,
            new Binding(
                nameof(DictionaryViewModel.SearchText),
                BindingMode.TwoWay
            )
        );

        var header = new VerticalStackLayout
        {
            Padding = new Thickness(14, 14, 14, 8),
            Spacing = 12,
            BackgroundColor = Ui.Background
        };

        var searchBorder = new Border
        {
            Content = _search,
            BackgroundColor = Ui.Surface,
            Stroke = Ui.Line,
            StrokeThickness = 1,
            Padding = new Thickness(10, 0),
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 18
            }
        };

        header.Children.Add(searchBorder);

        _chips.Children.Add(CreateChip("Todas"));

        _chips.Children.Add(CreateChip("Saludos"));

        _chips.Children.Add(CreateChip("Abecedario"));

        header.Children.Add(
            new ScrollView
            {
                Orientation = ScrollOrientation.Horizontal,
                Content = _chips
            }
        );

        _collection.Header = header;

        // La página envía el texto al ViewModel.
        _search.TextChanged += async (_, e) =>
        {
            _viewModel.SearchText = e.NewTextValue ?? "";

            await _viewModel.LoadEntriesAsync();
        };

        Content = _collection;
    }

    // =====================================
    // CREAR BOTONES DE CATEGORÍA
    // =====================================

    private Button CreateChip(string category)
    {
        bool selected =
            category == _viewModel.SelectedCategory;

        var button = new Button
        {
            Text = category,
            FontSize = 13,
            CornerRadius = 18,
            Padding = new Thickness(14, 7),

            BackgroundColor =
                selected ? Ui.Blue : Ui.Surface,

            TextColor =
                selected ? Colors.White : Ui.Ink,

            BorderColor = Ui.Line,
            BorderWidth = 1
        };

        button.Clicked += (_, _) =>
        {
            _viewModel.SelectCategoryCommand.Execute(
                category
            );

            UpdateCategoryStyles(category);
        };

        return button;
    }

    // =====================================
    // ACTUALIZAR ESTILOS DE CATEGORÍAS
    // =====================================

    private void UpdateCategoryStyles(
        string selectedCategory)
    {
        foreach (var child in _chips.Children)
        {
            if (child is not Button chip)
                continue;

            bool selected =
                chip.Text == selectedCategory;

            chip.BackgroundColor =
                selected ? Ui.Blue : Ui.Surface;

            chip.TextColor =
                selected ? Colors.White : Ui.Ink;
        }
    }

    // =====================================
    // DISEÑO DE CADA TARJETA
    // =====================================

    private static DataTemplate CreateEntryTemplate()
    {
        return new DataTemplate(() =>
        {
            var image = new Image
            {
                HeightRequest = 125,
                WidthRequest = 125,
                Aspect = Aspect.AspectFit
            };

            image.SetBinding(
                Image.SourceProperty,
                nameof(DictionaryEntry.ImageFile)
            );

            var imageContainer = new Border
            {
                HeightRequest = 140,
                WidthRequest = 140,
                HorizontalOptions = LayoutOptions.Center,
                BackgroundColor = Ui.PaleYellow,
                StrokeThickness = 0,

                StrokeShape = new RoundRectangle
                {
                    CornerRadius = 70
                },

                Content = image
            };

            var name = new Label
            {
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                TextColor = Ui.Ink,
                HorizontalTextAlignment =
                    TextAlignment.Center
            };

            name.SetBinding(
                Label.TextProperty,
                nameof(DictionaryEntry.Name)
            );

            var category = new Label
            {
                FontSize = 12,
                TextColor = Ui.Muted,
                HorizontalTextAlignment =
                    TextAlignment.Center
            };

            category.SetBinding(
                Label.TextProperty,
                nameof(DictionaryEntry.Category)
            );

            var stack = new VerticalStackLayout
            {
                Spacing = 8,

                Children =
                {
                    imageContainer,
                    name,
                    category
                }
            };

            return Ui.Card(stack, 10);
        });
    }

    // =====================================
    // ACTUALIZAR DICCIONARIO
    // =====================================

    public Task RefreshAsync()
    {
        return _viewModel.LoadEntriesAsync();
    }

    // =====================================
    // SELECCIONAR UNA SEÑA
    // =====================================

    private async void OnSelectionChanged(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault()
            is not DictionaryEntry selected)
        {
            return;
        }

        _collection.SelectedItem = null;

        _viewModel.SelectEntryCommand.Execute(selected);

        await MainPage.NavigateToAsync(
            new EntryDetailPage(selected)
        );

        _viewModel.ClearSelection();
    }
}