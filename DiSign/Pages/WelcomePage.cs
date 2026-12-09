using DiSign.Services;
using DiSign.ViewModels;

namespace DiSign;

public class WelcomePage : ContentPage
{
    private readonly WelcomeViewModel _viewModel = new();

    private bool _checkingSession;

    public WelcomePage()
    {
        BindingContext = _viewModel;

        Title = "DiSign";

        BackgroundColor = Ui.Background;

        var content = Ui.PageStack(28);

        content.VerticalOptions = LayoutOptions.Center;

        var logo = new Label
        {
            Text = "📖",
            FontSize = 80,
            HorizontalTextAlignment = TextAlignment.Center
        };

        var wordmark = new Label
        {
            FontSize = 44,
            FontAttributes = FontAttributes.Bold,
            HorizontalTextAlignment = TextAlignment.Center
        };

        wordmark.FormattedText = new FormattedString
        {
            Spans =
            {
                new Span
                {
                    Text = "Di",
                    TextColor = Ui.Ink
                },

                new Span
                {
                    Text = "Sign",
                    TextColor = Ui.Yellow
                }
            }
        };

        content.Children.Add(logo);

        content.Children.Add(wordmark);

        content.Children.Add(
            Ui.Subheading(
                "Diccionario interactivo de Lengua de Señas Mexicana"
            )
        );

        var error = Ui.Subheading("");

        error.TextColor = Colors.Red;

        error.SetBinding(
            Label.TextProperty,
            nameof(WelcomeViewModel.ErrorMessage)
        );

        content.Children.Add(error);

        content.Children.Add(
            Ui.PrimaryButton(
                "Comenzar",
                async (_, _) =>
                {
                    await Navigation.PushAsync(
                        new LoginPage()
                    );
                }
            )
        );

        Content = new Grid
        {
            Padding = 20,
            Children = { content }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_checkingSession)
            return;

        _checkingSession = true;

        try
        {
            await _viewModel.CheckSessionAsync();

            if (_viewModel.HasActiveSession)
            {
                App.ChangeRootPage(
                    new NavigationPage(new MainPage())
                );
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                ex.Message,
                "Aceptar"
            );
        }
        finally
        {
            _checkingSession = false;
        }
    }
}