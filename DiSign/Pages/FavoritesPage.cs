using DiSign.Models;
using DiSign.Services;
using Microsoft.Maui.Controls.Shapes;

namespace DiSign;

public class FavoritesPage : ContentPage, IRefreshableTab
{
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

        Margin = new Thickness(14)
    };

    private readonly Label _empty = new()
    {
        Text = "Todavía no tienes favoritos.\nAgrega palabras desde el diccionario.",
        FontSize = 16,
        TextColor = Ui.Muted,
        HorizontalTextAlignment = TextAlignment.Center,
        VerticalTextAlignment = TextAlignment.Center,
        IsVisible = false
    };

    public FavoritesPage()
    {
        Title = "Mis favoritos";

        BackgroundColor = Ui.Background;

        _collection.ItemTemplate = new DataTemplate(() =>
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
                HorizontalTextAlignment = TextAlignment.Center
            };

            name.SetBinding(
                Label.TextProperty,
                nameof(DictionaryEntry.Name)
            );

            var category = new Label
            {
                FontSize = 12,
                TextColor = Ui.Muted,
                HorizontalTextAlignment = TextAlignment.Center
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

        _collection.SelectionChanged += OnSelectionChanged;

        var layout = new Grid();

        layout.Add(_collection, 0, 0);

        layout.Add(_empty, 0, 0);

        Content = layout;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await RefreshAsync();
    }

    public async Task RefreshAsync()
    {
        var entries =
            await AppDataService.Instance.GetFavoriteEntriesAsync();

        _collection.ItemsSource = entries;

        _collection.IsVisible = entries.Count > 0;

        _empty.IsVisible = entries.Count == 0;
    }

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

        await Navigation.PushAsync(
            new EntryDetailPage(selected)
        );
    }
}