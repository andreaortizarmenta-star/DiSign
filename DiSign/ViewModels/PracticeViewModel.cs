using System.Collections.ObjectModel;
using System.Diagnostics;
using DiSign.Models;
using DiSign.Services;
using Microsoft.Maui.ApplicationModel;

namespace DiSign.ViewModels;

public class PracticeViewModel : BaseViewModel
{
    private readonly AppDataService _dataService =
        AppDataService.Instance;

    private readonly Stopwatch _stopwatch = new();

    private System.Threading.Timer? _timer;

    private List<DictionaryEntry> _allEntries = new();

    private List<DictionaryEntry> _questions = new();

    private int _questionIndex;

    private bool _answered;

    private bool _testStarted;

    private bool _finished;

    private bool _isScreenVisible = true;

    private bool _isApplicationActive = true;

    // =====================================
    // LISTAS DE PREGUNTAS Y RESPUESTAS
    // =====================================

    public ObservableCollection<DictionaryEntry> AnswerOptions
    {
        get;
    } = new();

    private DictionaryEntry? _currentEntry;

    public DictionaryEntry? CurrentEntry
    {
        get => _currentEntry;
        set => SetProperty(ref _currentEntry, value);
    }

    private string _currentImage = "";

    public string CurrentImage
    {
        get => _currentImage;
        set => SetProperty(ref _currentImage, value);
    }

    private string _questionCounter = "";

    public string QuestionCounter
    {
        get => _questionCounter;
        set => SetProperty(ref _questionCounter, value);
    }

    // =====================================
    // CONTADORES
    // =====================================

    private int _correctAnswers;

    public int CorrectAnswers
    {
        get => _correctAnswers;
        set => SetProperty(ref _correctAnswers, value);
    }

    private int _wrongAnswers;

    public int WrongAnswers
    {
        get => _wrongAnswers;
        set => SetProperty(ref _wrongAnswers, value);
    }

    private int _totalQuestions = 10;

    public int TotalQuestions
    {
        get => _totalQuestions;
        set => SetProperty(ref _totalQuestions, value);
    }

    // =====================================
    // ESTADO DE LAS RESPUESTAS
    // =====================================

    private bool _isAnswered;

    public bool IsAnswered
    {
        get => _isAnswered;
        set => SetProperty(ref _isAnswered, value);
    }

    private string _selectedAnswerId = "";

    public string SelectedAnswerId
    {
        get => _selectedAnswerId;
        set => SetProperty(ref _selectedAnswerId, value);
    }

    private string _correctAnswerId = "";

    public string CorrectAnswerId
    {
        get => _correctAnswerId;
        set => SetProperty(ref _correctAnswerId, value);
    }

    private string _feedback = "";

    public string Feedback
    {
        get => _feedback;
        set => SetProperty(ref _feedback, value);
    }

    private Color _feedbackColor = Colors.Transparent;

    public Color FeedbackColor
    {
        get => _feedbackColor;
        set => SetProperty(ref _feedbackColor, value);
    }

    // =====================================
    // PROGRESO Y TIEMPO
    // =====================================

    private double _progress;

    public double Progress
    {
        get => _progress;
        set => SetProperty(ref _progress, value);
    }

    private string _timerText = "00:00";

    public string TimerText
    {
        get => _timerText;
        set => SetProperty(ref _timerText, value);
    }

    private string _elapsedText = "";

    public string ElapsedText
    {
        get => _elapsedText;
        set => SetProperty(ref _elapsedText, value);
    }

    // =====================================
    // VISIBILIDAD DE LAS PANTALLAS
    // =====================================

    private bool _isIntroVisible = true;

    public bool IsIntroVisible
    {
        get => _isIntroVisible;
        set => SetProperty(ref _isIntroVisible, value);
    }

    private bool _isTestVisible;

    public bool IsTestVisible
    {
        get => _isTestVisible;
        set => SetProperty(ref _isTestVisible, value);
    }

    private bool _isResultsVisible;

    public bool IsResultsVisible
    {
        get => _isResultsVisible;
        set => SetProperty(ref _isResultsVisible, value);
    }

    // =====================================
    // RESULTADOS
    // =====================================

    private string _level = "";

    public string Level
    {
        get => _level;
        set => SetProperty(ref _level, value);
    }

    private string _reward = "";

    public string Reward
    {
        get => _reward;
        set => SetProperty(ref _reward, value);
    }

    private int _points;

    public int Points
    {
        get => _points;
        set => SetProperty(ref _points, value);
    }

    private int _percentage;

    public int Percentage
    {
        get => _percentage;
        set => SetProperty(ref _percentage, value);
    }

    // =====================================
    // COMANDOS
    // =====================================

    public Command LoadEntriesCommand { get; }

    public Command StartTestCommand { get; }

    public Command SelectAnswerCommand { get; }

    public Command RestartCommand { get; }

    // =====================================
    // CONSTRUCTOR
    // =====================================

    public PracticeViewModel()
    {
        LoadEntriesCommand = new Command(
            async () => await LoadEntriesAsync()
        );

        StartTestCommand = new Command(
            async () => await StartTestAsync()
        );

        SelectAnswerCommand = new Command(
            async parameter => await SelectAnswerAsync(parameter)
        );

        RestartCommand = new Command(
            RestartTest
        );
    }

    // =====================================
    // CARGAR LAS SEÑAS
    // =====================================

    public async Task LoadEntriesAsync()
    {
        if (_allEntries.Count > 0)
            return;

        if (IsBusy)
            return;

        IsBusy = true;

        try
        {
            _allEntries =
                await _dataService.GetEntriesAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage =
                "No se pudieron cargar las preguntas: " +
                ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    // =====================================
    // INICIAR TEST
    // =====================================

    public async Task StartTestAsync()
    {
        if (IsBusy)
            return;

        // Primero cargar las señas.
        await LoadEntriesAsync();

        if (_allEntries.Count < 4)
        {
            ErrorMessage =
                "Se necesitan al menos cuatro señas.";

            return;
        }

        IsBusy = true;

        try
        {
            _questionIndex = 0;

            CorrectAnswers = 0;

            WrongAnswers = 0;

            IsAnswered = false;

            _answered = false;

            _finished = false;

            _testStarted = true;

            TotalQuestions = Math.Min(10, _allEntries.Count);

            _questions = _allEntries
                .OrderBy(x => Random.Shared.Next())
                .Take(TotalQuestions)
                .ToList();

            IsIntroVisible = false;

            IsTestVisible = true;

            IsResultsVisible = false;

            Feedback = "";

            Progress = 0;

            StartTimer();

            LoadCurrentQuestion();
        }
        catch (Exception ex)
        {
            ErrorMessage =
                "No se pudo iniciar la práctica: " +
                ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    // =====================================
    // MOSTRAR PREGUNTA ACTUAL
    // =====================================

    private void LoadCurrentQuestion()
    {
        if (_questionIndex >= _questions.Count)
            return;

        _answered = false;

        IsAnswered = false;

        SelectedAnswerId = "";

        var current = _questions[_questionIndex];

        CurrentEntry = current;

        CurrentImage = current.ImageFile;

        CorrectAnswerId = current.Id;

        QuestionCounter =
            $"Pregunta {_questionIndex + 1} de {_questions.Count}";

        Progress =
            (double)(_questionIndex + 1) / _questions.Count;

        Feedback = "";

        FeedbackColor = Colors.Transparent;

        AnswerOptions.Clear();

        var wrongOptions = _allEntries
            .Where(x => x.Id != current.Id)
            .OrderBy(x => Random.Shared.Next())
            .Take(3);

        var options = wrongOptions
            .Append(current)
            .OrderBy(x => Random.Shared.Next())
            .ToList();

        foreach (var option in options)
        {
            AnswerOptions.Add(option);
        }
    }

    // =====================================
    // COMPROBAR RESPUESTA
    // =====================================

    public async Task SelectAnswerAsync(object? parameter)
    {
        if (parameter is not DictionaryEntry selectedEntry)
            return;

        if (_answered || _finished || CurrentEntry is null)
            return;

        _answered = true;

        IsAnswered = true;

        SelectedAnswerId = selectedEntry.Id;

        bool correct =
            selectedEntry.Id == CurrentEntry.Id;

        if (correct)
        {
            CorrectAnswers++;

            Feedback = "¡Correcto! Muy bien.";

            FeedbackColor = Color.FromArgb("#137A3F");
        }
        else
        {
            WrongAnswers++;

            Feedback =
                $"Incorrecto. La respuesta era: {CurrentEntry.Name}.";

            FeedbackColor = Color.FromArgb("#B42318");
        }

        await Task.Delay(1200);

        if (_finished)
            return;

        _questionIndex++;

        if (_questionIndex >= _questions.Count)
        {
            await FinishTestAsync();
        }
        else
        {
            LoadCurrentQuestion();
        }
    }

    // =====================================
    // FINALIZAR TEST
    // =====================================

    private async Task FinishTestAsync()
    {
        if (_finished)
            return;

        _finished = true;

        _testStarted = false;

        StopTimer();

        TimeSpan elapsed = _stopwatch.Elapsed;

        int total = _questions.Count;

        int pointsBonus;

        if (CorrectAnswers == total)
        {
            Level = "Experto";

            Reward = "🏆 Medalla de oro";

            pointsBonus = 50;
        }
        else if (CorrectAnswers >= 7)
        {
            Level = "Avanzado";

            Reward = "🥈 Medalla de plata";

            pointsBonus = 25;
        }
        else if (CorrectAnswers >= 5)
        {
            Level = "Intermedio";

            Reward = "🥉 Medalla de bronce";

            pointsBonus = 15;
        }
        else
        {
            Level = "Principiante";

            Reward = "🌱 Recompensa de participación";

            pointsBonus = 5;
        }

        Points = (CorrectAnswers * 10) + pointsBonus;

        Percentage =
            (int)((double)CorrectAnswers / total * 100);

        ElapsedText = FormatTime(elapsed, true);

        try
        {
            await _dataService.SavePracticeTestAsync(
                total,
                CorrectAnswers,
                WrongAnswers,
                Points,
                Level
            );
        }
        catch (Exception ex)
        {
            ErrorMessage =
                "No se pudieron guardar los resultados: " +
                ex.Message;
        }

        IsTestVisible = false;

        IsResultsVisible = true;

        Progress = 1;
    }

    // =====================================
    // FORMATO DEL TIEMPO
    // =====================================

    private static string FormatTime(
        TimeSpan elapsed,
        bool includeHours = false)
    {
        if (includeHours && elapsed.TotalHours >= 1)
        {
            return
                $"{(int)elapsed.TotalHours:00}:" +
                $"{elapsed.Minutes:00}:" +
                $"{elapsed.Seconds:00}";
        }

        return
            $"{(int)elapsed.TotalMinutes:00}:" +
            $"{elapsed.Seconds:00}";
    }

    // =====================================
    // CONTROL DEL CRONÓMETRO
    // =====================================

    private void StartTimer()
    {
        _stopwatch.Reset();

        TimerText = "00:00";

        UpdateTimerState();
    }

    private void UpdateTimerState()
    {
        if (!_testStarted ||
            _finished ||
            !_isScreenVisible ||
            !_isApplicationActive)
        {
            PauseTimer();
            return;
        }

        ResumeTimer();
    }

    private void ResumeTimer()
    {
        if (!_stopwatch.IsRunning)
        {
            _stopwatch.Start();
        }

        if (_timer is null)
        {
            _timer = new System.Threading.Timer(
                TimerTick,
                null,
                1000,
                1000
            );
        }
        else
        {
            _timer.Change(1000, 1000);
        }
    }

    private void PauseTimer()
    {
        if (_stopwatch.IsRunning)
        {
            _stopwatch.Stop();
        }

        _timer?.Change(
            Timeout.Infinite,
            Timeout.Infinite
        );

        UpdateTimerText();
    }

    private void StopTimer()
    {
        _stopwatch.Stop();

        _timer?.Change(
            Timeout.Infinite,
            Timeout.Infinite
        );

        UpdateTimerText();
    }

    private void TimerTick(object? state)
    {
        string time = FormatTime(_stopwatch.Elapsed);

        MainThread.BeginInvokeOnMainThread(() =>
        {
            TimerText = time;
        });
    }

    private void UpdateTimerText()
    {
        TimerText = FormatTime(_stopwatch.Elapsed);
    }

    // =====================================
    // CONTROL DE VISIBILIDAD
    // =====================================

    public void OnTabVisibilityChanged(bool isVisible)
    {
        _isScreenVisible = isVisible;

        UpdateTimerState();
    }

    public void SetApplicationActive(bool active)
    {
        _isApplicationActive = active;

        UpdateTimerState();
    }

    // =====================================
    // REINICIAR TEST
    // =====================================

    public void RestartTest()
    {
        StopTimer();

        _stopwatch.Reset();

        TimerText = "00:00";

        _questionIndex = 0;

        CorrectAnswers = 0;

        WrongAnswers = 0;

        IsAnswered = false;

        _answered = false;

        _finished = false;

        _testStarted = false;

        CurrentEntry = null;

        CurrentImage = "";

        SelectedAnswerId = "";

        CorrectAnswerId = "";

        QuestionCounter = "";

        Feedback = "";

        Progress = 0;

        Percentage = 0;

        Points = 0;

        Level = "";

        Reward = "";

        ElapsedText = "";

        AnswerOptions.Clear();

        _questions.Clear();

        IsTestVisible = false;

        IsResultsVisible = false;

        IsIntroVisible = true;

        ErrorMessage = "";
    }
}