using DiSign.Services;
using DiSign.ViewModels;

namespace DiSign;

public class ProgressPage : ContentPage
{
    private readonly ProgressViewModel _viewModel = new();

    private readonly Label _studied = CreateValueLabel();

    private readonly Label _learned = CreateValueLabel();

    private readonly Label _favorites = CreateValueLabel();

    private readonly Label _tests = CreateValueLabel();

    private readonly Label _points = CreateValueLabel();

    private readonly Label _perfect = CreateValueLabel();

    public ProgressPage()
    {
        BindingContext = _viewModel;

        Title = "Mi progreso";

        BackgroundColor = Ui.Background;

        // Conectar estadísticas con el ViewModel.
        _studied.SetBinding(
            Label.TextProperty,
            nameof(ProgressViewModel.StudiedCount)
        );

        _learned.SetBinding(
            Label.TextProperty,
            nameof(ProgressViewModel.LearnedCount)
        );

        _favorites.SetBinding(
            Label.TextProperty,
            nameof(ProgressViewModel.FavoritesCount)
        );

        _tests.SetBinding(
            Label.TextProperty,
            nameof(ProgressViewModel.TestsCount)
        );

        _points.SetBinding(
            Label.TextProperty,
            nameof(ProgressViewModel.Points)
        );

        _perfect.SetBinding(
            Label.TextProperty,
            nameof(ProgressViewModel.PerfectTests)
        );

        var content = Ui.PageStack(20);

        content.Children.Add(
            Ui.Heading("Mi progreso", 28)
        );

        content.Children.Add(
            Ui.Subheading(
                "Consulta tus resultados y recompensas."
            )
        );

        content.Children.Add(
            CreateStatCard(
                "Preguntas contestadas",
                _studied,
                "📚"
            )
        );

        content.Children.Add(
            CreateStatCard(
                "Respuestas correctas",
                _learned,
                "✅"
            )
        );

        content.Children.Add(
            CreateStatCard(
                "Favoritos",
                _favorites,
                "♥"
            )
        );

        content.Children.Add(
            CreateStatCard(
                "Tests terminados",
                _tests,
                "📝"
            )
        );

        content.Children.Add(
            CreateStatCard(
                "Puntos acumulados",
                _points,
                "🏆"
            )
        );

        content.Children.Add(
            CreateStatCard(
                "Tests perfectos",
                _perfect,
                "🥇"
            )
        );

        Content = new ScrollView
        {
            Content = content
        };
    }

    // =====================================
    // CREAR ETIQUETA DE VALOR
    // =====================================

    private static Label CreateValueLabel()
    {
        return new Label
        {
            FontSize = 30,
            FontAttributes = FontAttributes.Bold,
            TextColor = Ui.Blue
        };
    }

    // =====================================
    // CREAR TARJETA DE ESTADÍSTICA
    // =====================================

    private static Border CreateStatCard(
        string title,
        Label value,
        string icon)
    {
        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),

                new ColumnDefinition(GridLength.Star),

                new ColumnDefinition(GridLength.Auto)
            },

            ColumnSpacing = 12
        };

        grid.Add(
            new Label
            {
                Text = icon,
                FontSize = 28,
                VerticalTextAlignment = TextAlignment.Center
            },
            0,
            0
        );

        grid.Add(
            new Label
            {
                Text = title,
                FontSize = 14,
                TextColor = Ui.Ink,
                VerticalTextAlignment = TextAlignment.Center
            },
            1,
            0
        );

        grid.Add(
            value,
            2,
            0
        );

        return Ui.Card(grid);
    }

    // =====================================
    // CARGAR ESTADÍSTICAS
    // =====================================

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadProgressAsync();
    }
}