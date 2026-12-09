using DiSign.Services;
using DiSign.ViewModels;

namespace DiSign;

public class RegisterPage : ContentPage
{
    private readonly RegisterViewModel _viewModel = new();

    private readonly Entry _username =
        Ui.TextEntry("Crea un usuario");

    private readonly Entry _password =
        Ui.TextEntry(
            "Contraseña (mínimo 8 caracteres)",
            true
        );

    private readonly Entry _confirmation =
        Ui.TextEntry(
            "Confirma tu contraseña",
            true
        );

    public RegisterPage()
    {
        BindingContext = _viewModel;

        Title = "Registrarse";

        BackgroundColor = Ui.Background;

        _username.SetBinding(
            Entry.TextProperty,
            new Binding(
                nameof(RegisterViewModel.Username),
                BindingMode.TwoWay
            )
        );

        _password.SetBinding(
            Entry.TextProperty,
            new Binding(
                nameof(RegisterViewModel.Password),
                BindingMode.TwoWay
            )
        );

        _confirmation.SetBinding(
            Entry.TextProperty,
            new Binding(
                nameof(RegisterViewModel.Confirmation),
                BindingMode.TwoWay
            )
        );

        var content = Ui.PageStack(24);

        content.Children.Add(
            Ui.Heading("Crear cuenta", 29)
        );

        content.Children.Add(
            Ui.Subheading(
                "Regístrate para guardar tus favoritos y progreso."
            )
        );

        content.Children.Add(
            Ui.InputBorder(_username)
        );

        content.Children.Add(
            Ui.PasswordField(_password)
        );

        content.Children.Add(
            Ui.PasswordField(_confirmation)
        );

        var message = Ui.Subheading("");

        message.TextColor = Colors.Red;

        message.SetBinding(
            Label.TextProperty,
            nameof(RegisterViewModel.Message)
        );

        content.Children.Add(message);

        var registerButton = Ui.PrimaryButton(
            "Crear cuenta",
            (_, _) => { }
        );

        registerButton.SetBinding(
            Button.CommandProperty,
            nameof(RegisterViewModel.RegisterCommand)
        );

        content.Children.Add(registerButton);

        content.Children.Add(
            Ui.OutlineButton(
                "Volver",
                async (_, _) => await Navigation.PopAsync()
            )
        );

        Content = new ScrollView
        {
            Content = content
        };

        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    private async void OnViewModelPropertyChanged(
        object? sender,
        System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName ==
                nameof(RegisterViewModel.RegistrationSucceeded) &&
            _viewModel.RegistrationSucceeded)
        {
            await DisplayAlertAsync(
                "Cuenta creada",
                _viewModel.Message,
                "Continuar"
            );

            App.ChangeRootPage(
                new NavigationPage(new MainPage())
            );
        }
    }
}