using System.Collections.Specialized;
using System.ComponentModel;
using DiSign.Models;
using DiSign.Services;
using DiSign.ViewModels;
using Microsoft.Maui.Controls.Shapes;

namespace DiSign;

public class PracticePage : ContentPage,
    IRefreshableTab,
    ITabVisibilityAware
{
    private readonly PracticeViewModel _viewModel = new();

    private readonly ContentView _screenHost = new();

    private readonly ScrollView _introView;

    private readonly ScrollView _testView;

    private readonly ScrollView _resultsView;

    private readonly Image _image = new()
    {
        HeightRequest = 230,
        Aspect = Aspect.AspectFit
    };

    private readonly Label _counter = new()
    {
        FontSize = 14,
        TextColor = Ui.Muted,
        HorizontalTextAlignment = TextAlignment.Center
    };

    private readonly Label _question = new()
    {
        Text = "¿Qué seña representa esta imagen?",
        FontSize = 19,
        FontAttributes = FontAttributes.Bold,
        TextColor = Ui.Ink,
        HorizontalTextAlignment = TextAlignment.Center
    };

    private readonly Label _feedback = new()
    {
        FontSize = 16,
        FontAttributes = FontAttributes.Bold,
        HorizontalTextAlignment = TextAlignment.Center
    };

    private readonly Label _timerLabel = new()
    {
        Text = "00:00",
        FontSize = 17,
        FontAttributes = FontAttributes.Bold,
        TextColor = Ui.Blue,
        HorizontalTextAlignment = TextAlignment.Center,
        VerticalTextAlignment = TextAlignment.Center
    };

    private readonly Label _errorLabel = new()
    {
        FontSize = 13,
        TextColor = Colors.Red,
        HorizontalTextAlignment = TextAlignment.Center
    };

    private readonly ProgressBar _progress = new()
    {
        Progress = 0,
        ProgressColor = Ui.Blue,
        HeightRequest = 10
    };

    private readonly VerticalStackLayout _options = new()
    {
        Spacing = 10
    };

    private readonly List<(Button Button, DictionaryEntry Entry)>
        _answerButtons = new();

    public PracticePage()
    {
        BindingContext = _viewModel;

        Title = "Práctica";

        BackgroundColor = Ui.Background;

        _viewModel.PropertyChanged += OnViewModelPropertyChanged;

        _viewModel.AnswerOptions.CollectionChanged +=
            OnAnswerOptionsChanged;

        // ---------------------------------
        // PANTALLA DE BIENVENIDA
        // ---------------------------------

        var introLayout = Ui.PageStack(24);

        introLayout.VerticalOptions = LayoutOptions.Center;

        introLayout.Children.Add(
            new Label
            {
                Text = "✋",
                FontSize = 76,
                HorizontalTextAlignment =
                    TextAlignment.Center
            }
        );

        introLayout.Children.Add(
            Ui.Heading("¡Bienvenido a la práctica!", 27)
        );

        introLayout.Children.Add(
            Ui.Subheading(
                "Pon a prueba tus conocimientos de la Lengua de Señas Mexicana."
            )
        );

        introLayout.Children.Add(
            Ui.Card(new VerticalStackLayout
            {
                Spacing = 12,

                Children =
                {
                    Ui.Heading("¿Cómo funciona el test?", 19),

                    Ui.Body("• Observa la imagen de cada seña."),

                    Ui.Body("• Selecciona una de las cuatro respuestas."),

                    Ui.Body(
                        "• Recibirás un mensaje si tu respuesta es correcta o incorrecta."
                    ),

                    Ui.Body(
                        "• Al terminar conocerás tus resultados, nivel y recompensa."
                    )
                }
            })
        );

        introLayout.Children.Add(
            Ui.Card(new VerticalStackLayout
            {
                Spacing = 8,

                Children =
                {
                    Ui.Heading("10 preguntas", 24),

                    Ui.Subheading(
                        "El tiempo comenzará cuando presiones Comenzar."
                    )
                }
            })
        );

        var startButton = Ui.PrimaryButton(
     "Comenzar",
     async (_, _) => await _viewModel.StartTestAsync()
 );

        startButton.SetBinding(
            Button.CommandProperty,
            nameof(PracticeViewModel.StartTestCommand)
        );

        introLayout.Children.Add(startButton);

        var introError = new Label
        {
            FontSize = 13,
            TextColor = Colors.Red,
            HorizontalTextAlignment = TextAlignment.Center
        };

        introError.SetBinding(
            Label.TextProperty,
            nameof(PracticeViewModel.ErrorMessage)
        );

        introLayout.Children.Add(introError);

        _introView = new ScrollView
        {
            Content = introLayout
        };

        // ---------------------------------
        // PANTALLA DEL TEST
        // ---------------------------------

        var testLayout = Ui.PageStack(18);

        testLayout.Children.Add(
            Ui.Heading("Flashcards de señas", 26)
        );

        testLayout.Children.Add(
            Ui.Subheading(
                "Observa la imagen y selecciona la respuesta correcta."
            )
        );

        _counter.SetBinding(
            Label.TextProperty,
            nameof(PracticeViewModel.QuestionCounter)
        );

        testLayout.Children.Add(_counter);

        _progress.SetBinding(
            ProgressBar.ProgressProperty,
            nameof(PracticeViewModel.Progress)
        );

        testLayout.Children.Add(_progress);

        // Temporizador visual.
        var timerContent = new HorizontalStackLayout
        {
            HorizontalOptions = LayoutOptions.Center,

            VerticalOptions = LayoutOptions.Center,

            Spacing = 10,

            Children =
            {
                new Label
                {
                    Text = "⏱",
                    FontSize = 20,
                    VerticalTextAlignment = TextAlignment.Center
                },

                _timerLabel
            }
        };

        _timerLabel.SetBinding(
            Label.TextProperty,
            nameof(PracticeViewModel.TimerText)
        );

        var timerContainer = new Border
        {
            Content = timerContent,

            Padding = new Thickness(22, 8),

            HorizontalOptions = LayoutOptions.Center,

            BackgroundColor = Ui.Surface,

            Stroke = Ui.Blue,

            StrokeThickness = 1.5,

            StrokeShape = new RoundRectangle
            {
                CornerRadius = 10
            }
        };

        testLayout.Children.Add(timerContainer);

        // Imagen de la pregunta.
        _image.SetBinding(
            Image.SourceProperty,
            new Binding(
                nameof(PracticeViewModel.CurrentImage)
            )
        );

        var imageContainer = new Border
        {
            HeightRequest = 250,

            BackgroundColor = Ui.PaleYellow,

            StrokeThickness = 0,

            StrokeShape = new RoundRectangle
            {
                CornerRadius = 20
            },

            Content = _image
        };

        testLayout.Children.Add(imageContainer);

        testLayout.Children.Add(_question);

        testLayout.Children.Add(_options);

        // Mensaje de respuesta.
        _feedback.SetBinding(
            Label.TextProperty,
            nameof(PracticeViewModel.Feedback)
        );

        testLayout.Children.Add(_feedback);

        // Mensaje de error.
        _errorLabel.SetBinding(
            Label.TextProperty,
            nameof(PracticeViewModel.ErrorMessage)
        );

        testLayout.Children.Add(_errorLabel);

        _testView = new ScrollView
        {
            Content = testLayout
        };

        // ---------------------------------
        // PANTALLA DE RESULTADOS
        // ---------------------------------

        _resultsView = CreateResultsView();

        _screenHost.Content = _introView;

        Content = _screenHost;
    }

    // =====================================
    // CREAR PANTALLA DE RESULTADOS
    // =====================================

    private ScrollView CreateResultsView()
    {
        var layout = Ui.PageStack(20);

        layout.VerticalOptions = LayoutOptions.Center;

        layout.Children.Add(
            Ui.Heading("¡Test terminado!", 28)
        );

        layout.Children.Add(
            Ui.Subheading(
                "Estos son los resultados de tu examen."
            )
        );

        var table = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),

                new ColumnDefinition(GridLength.Auto)
            },

            RowSpacing = 16,

            ColumnSpacing = 20
        };

        AddBoundResultRow(
            table,
            "Total de preguntas",
            nameof(PracticeViewModel.TotalQuestions)
        );

        AddBoundResultRow(
            table,
            "Respuestas correctas",
            nameof(PracticeViewModel.CorrectAnswers)
        );

        AddBoundResultRow(
            table,
            "Respuestas incorrectas",
            nameof(PracticeViewModel.WrongAnswers)
        );

        AddBoundResultRow(
            table,
            "Porcentaje de aciertos",
            nameof(PracticeViewModel.Percentage),
            "%"
        );

        AddBoundResultRow(
            table,
            "Tiempo utilizado",
            nameof(PracticeViewModel.ElapsedText)
        );

        layout.Children.Add(
            Ui.Card(table)
        );

        // Nivel.
        var level = Ui.Heading("", 23);

        level.SetBinding(
            Label.TextProperty,
            new Binding(
                nameof(PracticeViewModel.Level),
                stringFormat: "Nivel: {0}"
            )
        );

        // Recompensa.
        var reward = Ui.Heading("", 24);

        reward.SetBinding(
            Label.TextProperty,
            nameof(PracticeViewModel.Reward)
        );

        // Puntos.
        var points = Ui.Body("");

        points.SetBinding(
            Label.TextProperty,
            new Binding(
                nameof(PracticeViewModel.Points),
                stringFormat: "Puntos obtenidos: {0}"
            )
        );

        layout.Children.Add(
            Ui.Card(new VerticalStackLayout
            {
                Spacing = 10,

                Children =
                {
                    level,
                    reward,
                    points
                }
            })
        );

        // Botón para reiniciar.
        var restartButton = Ui.PrimaryButton(
            "↻  Reiniciar test",
            (_, _) => { }
        );

        restartButton.SetBinding(
            Button.CommandProperty,
            nameof(PracticeViewModel.RestartCommand)
        );

        layout.Children.Add(restartButton);

        return new ScrollView
        {
            Content = layout
        };
    }

    // =====================================
    // FILAS DE RESULTADOS
    // =====================================

    private void AddBoundResultRow(
        Grid grid,
        string title,
        string propertyName,
        string suffix = "")
    {
        int row = grid.RowDefinitions.Count;

        grid.RowDefinitions.Add(
            new RowDefinition(GridLength.Auto)
        );

        var titleLabel = new Label
        {
            Text = title,

            FontSize = 14,

            TextColor = Ui.Ink,

            VerticalTextAlignment = TextAlignment.Center
        };

        var valueLabel = new Label
        {
            FontSize = 15,

            FontAttributes = FontAttributes.Bold,

            TextColor = Ui.Blue,

            VerticalTextAlignment = TextAlignment.Center
        };

        if (string.IsNullOrEmpty(suffix))
        {
            valueLabel.SetBinding(
                Label.TextProperty,
                propertyName
            );
        }
        else
        {
            valueLabel.SetBinding(
                Label.TextProperty,
                new Binding(
                    propertyName,
                    stringFormat: "{0}" + suffix
                )
            );
        }

        grid.Add(titleLabel, 0, row);

        grid.Add(valueLabel, 1, row);
    }

    // =====================================
    // CONTROL DE VISIBILIDAD
    // =====================================

    public void OnTabVisibilityChanged(bool isVisible)
    {
        _viewModel.OnTabVisibilityChanged(isVisible);
    }

    // =====================================
    // RECARGAR DATOS
    // =====================================

    public Task RefreshAsync()
    {
        return _viewModel.LoadEntriesAsync();
    }

    // =====================================
    // DETECTAR CAMBIOS EN LAS RESPUESTAS
    // =====================================

    private void OnAnswerOptionsChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        // La colección se reconstruye cuando se vacía
        // o cuando se agregan las cuatro opciones.
        if (e.Action == NotifyCollectionChangedAction.Reset ||
            _viewModel.AnswerOptions.Count == 4)
        {
            RebuildAnswerButtons();
        }
    }

    // =====================================
    // CREAR BOTONES DE RESPUESTA
    // =====================================

    private void RebuildAnswerButtons()
    {
        _options.Children.Clear();

        _answerButtons.Clear();

        foreach (var entry in _viewModel.AnswerOptions)
        {
            var button = new Button
            {
                Text = entry.Name,

                FontSize = 16,

                HeightRequest = 52,

                CornerRadius = 15,

                BackgroundColor = Ui.Surface,

                TextColor = Ui.Ink,

                BorderColor = Ui.Line,

                BorderWidth = 1,

                Command = _viewModel.SelectAnswerCommand,

                CommandParameter = entry
            };

            _answerButtons.Add((button, entry));

            _options.Children.Add(button);
        }

        UpdateAnswerButtonStyles();
    }

    // =====================================
    // CAMBIAR COLORES DE RESPUESTAS
    // =====================================

    private void UpdateAnswerButtonStyles()
    {
        foreach (var answer in _answerButtons)
        {
            answer.Button.IsEnabled =
                !_viewModel.IsAnswered;

            if (!_viewModel.IsAnswered)
            {
                answer.Button.BackgroundColor = Ui.Surface;

                answer.Button.TextColor = Ui.Ink;

                answer.Button.BorderColor = Ui.Line;

                continue;
            }

            if (answer.Entry.Id == _viewModel.CorrectAnswerId)
            {
                answer.Button.BackgroundColor =
                    Color.FromArgb("#DDF5E5");

                answer.Button.TextColor =
                    Color.FromArgb("#137A3F");

                answer.Button.BorderColor =
                    Color.FromArgb("#137A3F");
            }
            else if (
                answer.Entry.Id == _viewModel.SelectedAnswerId)
            {
                answer.Button.BackgroundColor =
                    Color.FromArgb("#FDE2E2");

                answer.Button.TextColor =
                    Color.FromArgb("#B42318");

                answer.Button.BorderColor =
                    Color.FromArgb("#B42318");
            }
            else
            {
                answer.Button.BackgroundColor = Ui.Surface;

                answer.Button.TextColor = Ui.Ink;

                answer.Button.BorderColor = Ui.Line;
            }
        }
    }

    // =====================================
    // ESCUCHAR CAMBIOS DEL VIEWMODEL
    // =====================================

    private void OnViewModelPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName ==
            nameof(PracticeViewModel.CurrentImage))
        {
            _image.Source =
                string.IsNullOrWhiteSpace(_viewModel.CurrentImage)
                ? null
                : ImageSource.FromFile(_viewModel.CurrentImage);
        }

        if (e.PropertyName ==
            nameof(PracticeViewModel.TimerText))
        {
            _timerLabel.Text = _viewModel.TimerText;
        }

        if (e.PropertyName ==
            nameof(PracticeViewModel.FeedbackColor))
        {
            _feedback.TextColor = _viewModel.FeedbackColor;
        }

        if (e.PropertyName ==
                nameof(PracticeViewModel.IsAnswered) ||
            e.PropertyName ==
                nameof(PracticeViewModel.SelectedAnswerId) ||
            e.PropertyName ==
                nameof(PracticeViewModel.CorrectAnswerId))
        {
            UpdateAnswerButtonStyles();
        }

        if (e.PropertyName ==
                nameof(PracticeViewModel.IsIntroVisible) ||
            e.PropertyName ==
                nameof(PracticeViewModel.IsTestVisible) ||
            e.PropertyName ==
                nameof(PracticeViewModel.IsResultsVisible))
        {
            UpdateScreen();
        }
    }

    // =====================================
    // CAMBIAR ENTRE INTRODUCCIÓN, TEST Y RESULTADOS
    // =====================================

    private void UpdateScreen()
    {
        if (_viewModel.IsIntroVisible)
        {
            _screenHost.Content = _introView;
        }
        else if (_viewModel.IsTestVisible)
        {
            _screenHost.Content = _testView;
        }
        else if (_viewModel.IsResultsVisible)
        {
            _screenHost.Content = _resultsView;
        }
    }
}