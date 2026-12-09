using DiSign.Models;
using DiSign.Services;
using DiSign.ViewModels;
using Microsoft.Maui.Controls.Shapes;

namespace DiSign;

public class EntryDetailPage : ContentPage
{
    private readonly EntryDetailViewModel _viewModel;

    private readonly Button _favoriteButton = new();

    public EntryDetailPage(DictionaryEntry entry)
    {
        _viewModel = new EntryDetailViewModel(entry);

        BindingContext = _viewModel;

        Title = entry.Name;

        BackgroundColor = Ui.Background;

        var content = Ui.PageStack(20);

        content.Children.Add(
            Ui.Heading(entry.Name, 30)
        );

        content.Children.Add(
            Ui.Subheading(entry.Category)
        );

        var signImage = new Image
        {
            Source = ImageSource.FromFile(entry.ImageFile),
            HeightRequest = 270,
            WidthRequest = 270,
            Aspect = Aspect.AspectFit
        };

        var imageContainer = new Border
        {
            HeightRequest = 290,
            HorizontalOptions = LayoutOptions.Fill,
            BackgroundColor = Ui.PaleYellow,
            StrokeThickness = 0,

            StrokeShape = new RoundRectangle
            {
                CornerRadius = 22
            },

            Content = signImage
        };

        content.Children.Add(imageContainer);

        content.Children.Add(
            Ui.Card(new VerticalStackLayout
            {
                Spacing = 8,

                Children =
                {
                    Ui.Heading("Descripción", 20),
                    Ui.Body(entry.Description)
                }
            })
        );

        _favoriteButton.HeightRequest = 52;

        _favoriteButton.CornerRadius = 24;

        _favoriteButton.BackgroundColor = Ui.Surface;

        _favoriteButton.TextColor = Ui.Blue;

        _favoriteButton.BorderColor = Ui.Blue;

        _favoriteButton.BorderWidth = 1;

        _favoriteButton.SetBinding(
            Button.TextProperty,
            nameof(EntryDetailViewModel.FavoriteButtonText)
        );

        _favoriteButton.SetBinding(
            Button.CommandProperty,
            nameof(EntryDetailViewModel.ToggleFavoriteCommand)
        );

        content.Children.Add(_favoriteButton);

        // Se conserva la navegación existente de la función de cámara.
        /*content.Children.Add(
            Ui.PrimaryButton(
                "📷  Intentarlo",
                async (_, _) =>
                {
                    await MainPage.NavigateToAsync(
                        new SignPracticePage(entry)
                    );
                }
            )
        );*/

        Content = new ScrollView
        {
            Content = content
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadFavoriteAsync();
    }
}