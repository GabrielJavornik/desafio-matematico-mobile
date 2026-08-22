namespace MathGame;

public partial class MainPage : ContentPage
{
    private const int TotalQuestions = 10;
    private const int SecondsPerQuestion = 30;

    private readonly Random _random = new();
    private readonly IDispatcherTimer _questionTimer;
    private readonly List<Operation> _selectedOperations = [];

    private int _correctAnswer;
    private int _currentQuestion;
    private int _correctCount;
    private int _wrongCount;
    private int _score;
    private int _remainingSeconds;
    private int _difficultyMultiplier;
    private int _maximumNumber;
    private double _totalResponseSeconds;
    private bool _gameIsActive;
    private bool _processingAnswer;
    private bool _updatingAnswerText;

    public MainPage()
    {
        InitializeComponent();

        _questionTimer = Dispatcher.CreateTimer();
        _questionTimer.Interval = TimeSpan.FromSeconds(1);
        _questionTimer.Tick += QuestionTimer_Tick;
    }

    private async void StartButton_Clicked(object? sender, EventArgs e)
    {
        if (!LoadSelectedOperations())
        {
            await DisplayAlertAsync(
                "Escolha uma operação",
                "Selecione pelo menos uma operação matemática para começar.",
                "OK");
            return;
        }

        ConfigureDifficulty();

        _questionTimer.Stop();
        _currentQuestion = 1;
        _correctCount = 0;
        _wrongCount = 0;
        _score = 0;
        _totalResponseSeconds = 0;
        _gameIsActive = true;
        _processingAnswer = false;

        ResultsPanel.IsVisible = false;
        GamePanel.IsVisible = true;
        StartButton.Text = "Reiniciar partida";
        SetConfigurationEnabled(false);
        UpdateScoreboard();
        GenerateQuestion();
    }

    private bool LoadSelectedOperations()
    {
        _selectedOperations.Clear();

        if (AdditionCheckBox.IsChecked)
            _selectedOperations.Add(Operation.Addition);
        if (SubtractionCheckBox.IsChecked)
            _selectedOperations.Add(Operation.Subtraction);
        if (MultiplicationCheckBox.IsChecked)
            _selectedOperations.Add(Operation.Multiplication);
        if (DivisionCheckBox.IsChecked)
            _selectedOperations.Add(Operation.Division);

        return _selectedOperations.Count > 0;
    }

    private void ConfigureDifficulty()
    {
        switch (DifficultyPicker.SelectedIndex)
        {
            case 1:
                _maximumNumber = 50;
                _difficultyMultiplier = 2;
                break;
            case 2:
                _maximumNumber = 100;
                _difficultyMultiplier = 3;
                break;
            default:
                _maximumNumber = 10;
                _difficultyMultiplier = 1;
                break;
        }
    }

    private void GenerateQuestion()
    {
        _processingAnswer = false;
        FeedbackLabel.Text = string.Empty;
        AnswerEntry.Text = string.Empty;
        CheckAnswerButton.IsEnabled = true;

        Operation operation = _selectedOperations[_random.Next(_selectedOperations.Count)];
        int firstNumber;
        int secondNumber;

        switch (operation)
        {
            case Operation.Addition:
                firstNumber = NextNumber();
                secondNumber = NextNumber();
                _correctAnswer = firstNumber + secondNumber;
                OperationLabel.Text = "+";
                break;

            case Operation.Subtraction:
                firstNumber = NextNumber();
                secondNumber = NextNumber();
                if (secondNumber > firstNumber)
                    (firstNumber, secondNumber) = (secondNumber, firstNumber);
                _correctAnswer = firstNumber - secondNumber;
                OperationLabel.Text = "−";
                break;

            case Operation.Multiplication:
                firstNumber = NextNumber();
                secondNumber = NextNumber();
                _correctAnswer = firstNumber * secondNumber;
                OperationLabel.Text = "×";
                break;

            default:
                GenerateExactDivision(out firstNumber, out secondNumber);
                _correctAnswer = firstNumber / secondNumber;
                OperationLabel.Text = "÷";
                break;
        }

        FirstNumberLabel.Text = firstNumber.ToString();
        SecondNumberLabel.Text = secondNumber.ToString();
        QuestionProgressLabel.Text = $"Questão {_currentQuestion} de {TotalQuestions}";
        QuestionProgressBar.Progress = (double)_currentQuestion / TotalQuestions;

        ResetTimer();
        AnswerEntry.Focus();
    }

    private int NextNumber() => _random.Next(1, _maximumNumber + 1);

    private void GenerateExactDivision(out int dividend, out int divisor)
    {
        divisor = _random.Next(1, Math.Max(2, (int)Math.Sqrt(_maximumNumber) + 1));
        int maximumQuotient = Math.Max(1, _maximumNumber / divisor);
        int quotient = _random.Next(1, maximumQuotient + 1);
        dividend = divisor * quotient;
    }

    private void ResetTimer()
    {
        _questionTimer.Stop();
        _remainingSeconds = SecondsPerQuestion;
        UpdateTimerDisplay();
        _questionTimer.Start();
    }

    private async void QuestionTimer_Tick(object? sender, EventArgs e)
    {
        if (!_gameIsActive || _processingAnswer)
            return;

        _remainingSeconds--;
        UpdateTimerDisplay();

        if (_remainingSeconds > 0)
            return;

        _questionTimer.Stop();
        _processingAnswer = true;
        CheckAnswerButton.IsEnabled = false;
        _wrongCount++;
        _totalResponseSeconds += SecondsPerQuestion;
        FeedbackLabel.Text = $"Tempo esgotado! A resposta era {_correctAnswer}.";
        FeedbackLabel.TextColor = Color.FromArgb("#DC2626");
        UpdateScoreboard();

        await AdvanceAfterFeedbackAsync();
    }

    private void UpdateTimerDisplay()
    {
        TimerLabel.Text = $"{_remainingSeconds}s";
        TimerProgressBar.Progress = (double)_remainingSeconds / SecondsPerQuestion;

        string color;
        if (_remainingSeconds <= 5)
            color = "#DC2626";
        else if (_remainingSeconds <= 15)
            color = "#EA580C";
        else
            color = "#16A34A";

        TimerLabel.TextColor = Color.FromArgb(color);
        TimerProgressBar.ProgressColor = Color.FromArgb(color);
    }

    private async void CheckAnswerButton_Clicked(object? sender, EventArgs e)
    {
        await CheckAnswerAsync();
    }

    private async void AnswerEntry_Completed(object? sender, EventArgs e)
    {
        await CheckAnswerAsync();
    }

    private async Task CheckAnswerAsync()
    {
        if (!_gameIsActive || _processingAnswer)
            return;

        if (!int.TryParse(AnswerEntry.Text, out int answer))
        {
            FeedbackLabel.Text = "Digite uma resposta numérica antes de continuar.";
            FeedbackLabel.TextColor = Color.FromArgb("#DC2626");
            return;
        }

        _processingAnswer = true;
        _questionTimer.Stop();
        CheckAnswerButton.IsEnabled = false;
        _totalResponseSeconds += SecondsPerQuestion - _remainingSeconds;

        if (answer == _correctAnswer)
        {
            _correctCount++;
            int pointsEarned = CalculatePoints();
            _score += pointsEarned;
            FeedbackLabel.Text = $"Resposta correta! +{pointsEarned} pontos";
            FeedbackLabel.TextColor = Color.FromArgb("#16A34A");
        }
        else
        {
            _wrongCount++;
            FeedbackLabel.Text = $"Resposta incorreta. O resultado era {_correctAnswer}.";
            FeedbackLabel.TextColor = Color.FromArgb("#DC2626");
        }

        UpdateScoreboard();
        await AdvanceAfterFeedbackAsync();
    }

    private int CalculatePoints()
    {
        int basePoints = 100 * _difficultyMultiplier;
        int speedBonus = _remainingSeconds * 5 * _difficultyMultiplier;
        return basePoints + speedBonus;
    }

    private async Task AdvanceAfterFeedbackAsync()
    {
        await Task.Delay(1100);

        if (!_gameIsActive)
            return;

        if (_currentQuestion >= TotalQuestions)
        {
            FinishGame();
            return;
        }

        _currentQuestion++;
        GenerateQuestion();
    }

    private void UpdateScoreboard()
    {
        CorrectLabel.Text = $"✓ Acertos: {_correctCount}";
        WrongLabel.Text = $"✕ Erros: {_wrongCount}";
        ScoreLabel.Text = $"{_score} pts";
    }

    private void FinishGame()
    {
        _questionTimer.Stop();
        _gameIsActive = false;
        _processingAnswer = false;
        QuestionProgressBar.Progress = 1;

        double accuracy = _correctCount * 100.0 / TotalQuestions;
        double averageTime = _totalResponseSeconds / TotalQuestions;

        PerformanceLabel.Text = ClassifyPerformance(accuracy);
        FinalScoreLabel.Text = $"{_score} pontos";
        FinalAccuracyLabel.Text = $"{accuracy:0}%";
        FinalCorrectLabel.Text = $"{_correctCount}/{TotalQuestions}";
        AverageTimeLabel.Text = $"{averageTime:0.0}s";

        GamePanel.IsVisible = false;
        ResultsPanel.IsVisible = true;
        StartButton.Text = "Iniciar nova partida";
        SetConfigurationEnabled(true);
    }

    private static string ClassifyPerformance(double accuracy) => accuracy switch
    {
        >= 90 => "Mestre da matemática!",
        >= 70 => "Ótimo desempenho!",
        >= 50 => "Bom progresso!",
        _ => "Continue praticando!"
    };

    private void SetConfigurationEnabled(bool enabled)
    {
        AdditionCheckBox.IsEnabled = enabled;
        SubtractionCheckBox.IsEnabled = enabled;
        MultiplicationCheckBox.IsEnabled = enabled;
        DivisionCheckBox.IsEnabled = enabled;
        DifficultyPicker.IsEnabled = enabled;
    }

    private void AnswerEntry_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_updatingAnswerText)
            return;

        string value = e.NewTextValue ?? string.Empty;
        string numericValue = new(value.Where(char.IsDigit).ToArray());

        if (value == numericValue)
            return;

        _updatingAnswerText = true;
        AnswerEntry.Text = numericValue;
        AnswerEntry.CursorPosition = numericValue.Length;
        _updatingAnswerText = false;

        FeedbackLabel.Text = "Use apenas números na resposta.";
        FeedbackLabel.TextColor = Color.FromArgb("#DC2626");
    }

    protected override void OnDisappearing()
    {
        _questionTimer.Stop();
        base.OnDisappearing();
    }

    private enum Operation
    {
        Addition,
        Subtraction,
        Multiplication,
        Division
    }
}
