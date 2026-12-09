using DiSign.Services;
using DiSign.ViewModels;
using Microsoft.Maui.Controls.Shapes;

namespace DiSign;

// Permite actualizar los datos de cada sección.
public interface IRefreshableTab
{
    Task RefreshAsync();
}

// Permite avisar a cada sección si está visible.
public interface ITabVisibilityAware
{
    void OnTabVisibilityChanged(bool isVisible);
}

public partial class MainPage : ContentPage
{
    public static MainPage? Current { get; private set; }

    private readonly MainViewModel _viewModel = new();

    private readonly ContentView _contentHost = new();

    private readonly ContentPage[] _pages;

    private readonly View[] _pageViews;

    private readonly Border[] _navigationItems = new Border[4];

    private int _selectedIndex;

    private bool _isNavigationVisible;

    private bool _isApplicationActive = true;

    private readonly string[] _titles =
    {
        "Diccionario",
        "Práctica",
        "Favoritos",
        "Perfil"
    };

    private readonly string[] _icons =
    {
        "📖",
        "✋",
        "♥",
        "👤"
    };

    public MainPage()
    {
        InitializeComponent();

        BindingContext = _viewModel;
        Current = this;
        BackgroundColor = Ui.Background;

        _pages = new ContentPage[]
        {
            new DictionaryPage(),
            new PracticePage(),
            new FavoritesPage(),
            new ProfilePage()
        };

        _pageViews = new View[_pages.Length];

        for (int i = 0; i < _pages.Length; i++)
        {
            _pageViews[i] = _pages[i].Content ?? new ContentView();
            _pages[i].Content = null;
        }

        _contentHost.Content = _pageViews[0];
        _contentHost.BackgroundColor = Ui.Background;
        RootGrid.Add(_contentHost, 0, 0);

        var menuGrid = new Grid
        {
            ColumnSpacing = 4,
            Padding = new Thickness(8, 6)
        };

        for (int i = 0; i < 4; i++)
        {
            menuGrid.ColumnDefinitions.Add(
                new ColumnDefinition(GridLength.Star)
            );

            _navigationItems[i] = CreateNavigationItem(i);
            menuGrid.Add(_navigationItems[i], i, 0);
        }

        var bottomBar = new Border
        {
            Content = menuGrid,
            BackgroundColor = Ui.Surface,
            Stroke = Ui.Line,
            StrokeThickness = 1,
            Padding = 0,
            StrokeShape = new Rectangle()
        };

        RootGrid.Add(bottomBar, 0, 1);

        UpdateNavigationStyles();
    }

    public static void ClearCurrent()
    {
        Current = null;
    }

    public void SetApplicationActive(bool active)
    {
        _isApplicationActive = active;
        UpdateTabVisibility();
    }

    private void UpdateTabVisibility()
    {
        for (int i = 0; i < _pages.Length; i++)
        {
            if (_pages[i] is ITabVisibilityAware page)
            {
                bool visible =
                    _isNavigationVisible &&
                    _isApplicationActive &&
                    i == _selectedIndex;

                page.OnTabVisibilityChanged(visible);
            }
        }
    }

    public static Task NavigateToAsync(Page page)
    {
        if (Current is null)
            return Task.CompletedTask;

        return Current.Navigation.PushAsync(page);
    }

    private Border CreateNavigationItem(int index)
    {
        var icon = new Label
        {
            Text = _icons[index],
            FontSize = 21,
            HorizontalTextAlignment = TextAlignment.Center
        };

        var title = new Label
        {
            Text = _titles[index],
            FontSize = 11,
            HorizontalTextAlignment = TextAlignment.Center
        };

        var stack = new VerticalStackLayout
        {
            Spacing = 2,
            Padding = new Thickness(2, 4),
            Children = { icon, title }
        };

        var border = new Border
        {
            Content = stack,
            Padding = 4,
            StrokeThickness = 0,
            BackgroundColor = Ui.Surface,
            StrokeShape = new RoundRectangle { CornerRadius = 14 }
        };

        var tap = new TapGestureRecognizer();

        tap.Tapped += async (_, _) =>
        {
            _viewModel.SelectTabCommand.Execute(index);

            await SelectTabAsync(
                _viewModel.SelectedTabIndex
            );
        };

        border.GestureRecognizers.Add(tap);

        return border;
    }

    private async Task SelectTabAsync(int index)
    {
        if (index < 0 || index >= _pages.Length)
            return;

        _selectedIndex = index;

        _viewModel.SelectedTabIndex = index;

        _contentHost.Content = _pageViews[index];

        _contentHost.BackgroundColor = Ui.Background;

        UpdateNavigationStyles();

        UpdateTabVisibility();

        await RefreshSelectedPageAsync();
    }

    private void UpdateNavigationStyles()
    {
        for (int i = 0; i < _navigationItems.Length; i++)
        {
            bool selected = i == _selectedIndex;

            var item = _navigationItems[i];

            item.BackgroundColor =
                selected ? Ui.SelectedTab : Ui.Surface;

            // Comprobaciones para evitar advertencias
            // por referencias nulas.
            if (item.Content is not VerticalStackLayout stack)
                continue;

            if (stack.Children.Count < 2 ||
                stack.Children[0] is not Label icon ||
                stack.Children[1] is not Label title)
            {
                continue;
            }

            icon.TextColor =
                selected ? Ui.Blue : Ui.Muted;

            title.TextColor =
                selected ? Ui.Blue : Ui.Muted;

            title.FontAttributes = selected
                ? FontAttributes.Bold
                : FontAttributes.None;
        }
    }

    private async Task RefreshSelectedPageAsync()
    {
        if (_pages[_selectedIndex] is IRefreshableTab refreshable)
        {
            await refreshable.RefreshAsync();
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _isNavigationVisible = true;

        UpdateTabVisibility();

        await RefreshSelectedPageAsync();
    }

    protected override void OnDisappearing()
    {
        _isNavigationVisible = false;

        UpdateTabVisibility();

        base.OnDisappearing();
    }
}