using DiSign.Services;
using DiSign.ViewModels;
using Microsoft.Maui.Controls.Shapes;

namespace DiSign;

public class ProfilePage : ContentPage, IRefreshableTab
{
    private readonly ProfileViewModel _viewModel = new();

    private readonly Label _username = new()
    {
        Text = "Usuario",
        FontSize = 23,
        FontAttributes = FontAttributes.Bold,
        TextColor = Ui.Ink,
        HorizontalTextAlignment = TextAlignment.Center
    };

    public ProfilePage()
    {
        BindingContext = _viewModel;

        Title = "Perfil";

        BackgroundColor = Ui.Background;

        _username.SetBinding(
            Label.TextProperty,
            nameof(ProfileViewModel.Username)
        );

        var content = Ui.PageStack(20);

        var avatar = new Border
        {
            WidthRequest = 112,
            HeightRequest = 112,
            HorizontalOptions = LayoutOptions.Center,
            BackgroundColor = Ui.SelectedTab,
            Stroke = Ui.Blue,
            StrokeThickness = 2,

            StrokeShape = new RoundRectangle
            {
                CornerRadius = 56
            },

            Content = new Label
            {
                Text = "👤",
                FontSize = 54,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            }
        };

        content.Children.Add(avatar);

        content.Children.Add(_username);

        // Mis favoritos.
        content.Children.Add(
            CreateOption(
                "⭐",
                "Mis favoritos",
                async () =>
                {
                    await MainPage.NavigateToAsync(
                        new FavoritesPage()
                    );
                }
            )
        );

        // Mi progreso.
        content.Children.Add(
            CreateOption(
                "▥",
                "Mi progreso",
                async () =>
                {
                    await MainPage.NavigateToAsync(
                        new ProgressPage()
                    );
                }
            )
        );

        // Configuración.
        content.Children.Add(
            CreateOption(
                "⚙",
                "Configuración",
                async () =>
                {
                    await MainPage.NavigateToAsync(
                        new SettingsPage()
                    );
                }
            )
        );

        // Acerca de.
        content.Children.Add(
            CreateOption(
                "ⓘ",
                "Acerca de",
                async () =>
                {
                    await MainPage.NavigateToAsync(
                        new AboutPage()
                    );
                }
            )
        );

        content.Children.Add(
            Ui.OutlineButton(
                "Cerrar sesión",
                OnLogoutClicked
            )
        );

        Content = new ScrollView
        {
            Content = content
        };
    }

    // =====================================
    // ACTUALIZAR DATOS DEL PERFIL
    // =====================================

    public Task RefreshAsync()
    {
        return _viewModel.LoadProfileAsync();
    }

    // =====================================
    // CREAR OPCIONES DEL MENÚ
    // =====================================

    private static Border CreateOption(
        string icon,
        string title,
        Func<Task> action)
    {
        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),

                new ColumnDefinition(GridLength.Star),

                new ColumnDefinition(GridLength.Auto)
            },

            ColumnSpacing = 14
        };

        grid.Add(
            new Label
            {
                Text = icon,
                FontSize = 23,
                TextColor = Ui.Yellow,
                VerticalTextAlignment = TextAlignment.Center
            },
            0,
            0
        );

        grid.Add(
            new Label
            {
                Text = title,
                FontSize = 16,
                TextColor = Ui.Ink,
                VerticalTextAlignment = TextAlignment.Center
            },
            1,
            0
        );

        grid.Add(
            new Label
            {
                Text = "›",
                FontSize = 26,
                TextColor = Ui.Muted,
                VerticalTextAlignment = TextAlignment.Center
            },
            2,
            0
        );

        var card = Ui.Card(grid, 15);

        var tap = new TapGestureRecognizer();

        tap.Tapped += async (_, _) => await action();

        card.GestureRecognizers.Add(tap);

        return card;
    }

    // =====================================
    // CERRAR SESIÓN
    // =====================================

    private async void OnLogoutClicked(
        object? sender,
        EventArgs e)
    {
        await App.LogoutAsync();
    }
}