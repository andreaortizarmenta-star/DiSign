using Microsoft.Maui.ApplicationModel;
using DiSign.Services;
using DiSign.ViewModels;

namespace DiSign;

public class LoginPage : ContentPage
{
    private readonly LoginViewModel _viewModel = new();

    private readonly Entry _username =
        Ui.TextEntry("Usuario");

    private readonly Entry _password =
        Ui.TextEntry("Contraseña", true);

    public LoginPage()
    {
        BindingContext = _viewModel;

        Title = "Iniciar sesión";

        BackgroundColor = Ui.Background;

        _username.SetBinding(
            Entry.TextProperty,
            new Binding(
                nameof(LoginViewModel.Username),
                BindingMode.TwoWay
            )
        );

        _password.SetBinding(
            Entry.TextProperty,
            new Binding(
                nameof(LoginViewModel.Password),
                BindingMode.TwoWay
            )
        );

        var content = Ui.PageStack(24);

        content.Children.Add(
            Ui.Heading("Bienvenido", 30)
        );

        content.Children.Add(
            Ui.Subheading("Inicia sesión para continuar")
        );

        content.Children.Add(
            Ui.InputBorder(_username)
        );

        content.Children.Add(
            Ui.PasswordField(_password)
        );

        var message = Ui.Subheading("");

        message.TextColor = Colors.Red;

        message.SetBinding(
            Label.TextProperty,
            nameof(LoginViewModel.Message)
        );

        content.Children.Add(message);

        var loginButton = Ui.PrimaryButton(
            "Iniciar sesión",
            (_, _) => { }
        );

        loginButton.SetBinding(
            Button.CommandProperty,
            nameof(LoginViewModel.LoginCommand)
        );

        content.Children.Add(loginButton);

        content.Children.Add(
            Ui.OutlineButton(
                "Registrarse",
                async (_, _) =>
                {
                    await Navigation.PushAsync(
                        new RegisterPage()
                    );
                }
            )
        );

        Content = new ScrollView
        {
            Content = content
        };

        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    private void OnViewModelPropertyChanged(
        object? sender,
        System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName ==
                nameof(LoginViewModel.LoginSucceeded) &&
            _viewModel.LoginSucceeded)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                App.ChangeRootPage(
                    new NavigationPage(new MainPage())
                );
            });
        }
    }
}