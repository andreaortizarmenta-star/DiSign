using DiSign.Services;
using DiSign.ViewModels;

namespace DiSign;

public class SettingsPage : ContentPage
{
    private readonly SettingsViewModel _viewModel = new();

    private readonly Switch _darkSwitch = new()
    {
        IsToggled = Ui.IsDark,
        OnColor = Ui.Blue,
        ThumbColor = Ui.Yellow
    };

    public SettingsPage()
    {
        BindingContext = _viewModel;

        Title = "Configuración";

        BackgroundColor = Ui.Background;

        // Conectar interruptor al ViewModel.
        _darkSwitch.SetBinding(
            Switch.IsToggledProperty,
            new Binding(
                nameof(SettingsViewModel.IsDarkMode),
                BindingMode.TwoWay
            )
        );

        var content = Ui.PageStack(20);

        content.Children.Add(
            Ui.Heading("Configuración", 28)
        );

        content.Children.Add(
            Ui.Subheading(
                "Personaliza la apariencia de DiSign."
            )
        );

        var themeGrid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),

                new ColumnDefinition(GridLength.Auto)
            },

            ColumnSpacing = 12
        };

        var themeText = new VerticalStackLayout
        {
            Spacing = 5,

            Children =
            {
                Ui.Heading("Modo oscuro", 18),

                Ui.Subheading(
                    "Cambiar los colores de toda la aplicación."
                )
            }
        };

        themeGrid.Add(themeText, 0, 0);

        themeGrid.Add(_darkSwitch, 1, 0);

        content.Children.Add(
            Ui.Card(themeGrid)
        );

        // Evento del tema oscuro.
        _darkSwitch.Toggled += OnThemeChanged;

        content.Children.Add(
            Ui.Card(new VerticalStackLayout
            {
                Spacing = 8,

                Children =
                {
                    Ui.Heading("Restablecer progreso", 18),

                    Ui.Body(
                        "Reinicia las estadísticas de aprendizaje sin borrar tu cuenta ni tus favoritos."
                    )
                }
            })
        );

        content.Children.Add(
            Ui.OutlineButton(
                "Restablecer estadísticas",
                OnResetClicked
            )
        );

        Content = new ScrollView
        {
            Content = content
        };
    }

    // =====================================
    // CAMBIAR TEMA
    // =====================================

    private void OnThemeChanged(
        object? sender,
        ToggledEventArgs e)
    {
        _viewModel.ChangeTheme(e.Value);

        // Se reconstruye la raíz para aplicar
        // los colores a todas las páginas.
        App.ChangeRootPage(
            new NavigationPage(new MainPage())
        );
    }

    // =====================================
    // RESTABLECER PROGRESO
    // =====================================

    private async void OnResetClicked(
        object? sender,
        EventArgs e)
    {
        bool confirm = await DisplayAlertAsync(
            "Restablecer progreso",
            "¿Seguro que deseas reiniciar tus estadísticas?",
            "Restablecer",
            "Cancelar"
        );

        if (!confirm)
            return;

        await _viewModel.ResetProgressAsync();

        await DisplayAlertAsync(
            _viewModel.ResetCompleted ? "Listo" : "Error",
            _viewModel.Message,
            "Aceptar"
        );
    }
}