
namespace DiSign;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        var window = new Window(
            new NavigationPage(
                new WelcomePage()
            )
        );

        // La aplicación pierde el enfoque.
        window.Deactivated += (_, _) =>
        {
            global::DiSign.MainPage.Current?
                .SetApplicationActive(false);
        };

        // La aplicación pasa a segundo plano.
        window.Stopped += (_, _) =>
        {
            global::DiSign.MainPage.Current?
                .SetApplicationActive(false);
        };

        // La aplicación vuelve a estar activa.
        window.Activated += (_, _) =>
        {
            global::DiSign.MainPage.Current?
                .SetApplicationActive(true);
        };

        // La aplicación vuelve después de estar suspendida.
        window.Resumed += (_, _) =>
        {
            global::DiSign.MainPage.Current?
                .SetApplicationActive(true);
        };

        return window;
    }

    public static void ChangeRootPage(Page page)
    {
        var app = Application.Current as App;

        if (app is null)
            return;

        var window = app.Windows.FirstOrDefault();

        if (window is null)
            return;

        window.Page = page;
    }

    public static async Task LogoutAsync()
    {
        var app = Application.Current as App;

        if (app is null)
            return;

        var window = app.Windows.FirstOrDefault();

        if (window is null || window.Page is null)
            return;

        bool confirm = await window.Page.DisplayAlertAsync(
            "Cerrar sesión",
            "¿Estás seguro de que quieres cerrar tu sesión?",
            "Sí, cerrar sesión",
            "Cancelar"
        );

        if (!confirm)
            return;

        DiSign.Services.AppDataService.Instance.Logout();

        global::DiSign.MainPage.ClearCurrent();

        window.Page = new NavigationPage(
            new WelcomePage()
        );
    }
}
