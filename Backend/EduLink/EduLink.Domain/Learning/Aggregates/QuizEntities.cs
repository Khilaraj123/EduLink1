using EduLink.Domain.Common;

namespace EduLink.Domain.Learning.Aggregates;

public class QuizQuestion : BaseEntity
{
    private readonly List<QuizOption> _options = new();

    private QuizQuestion() { }

    internal QuizQuestion(Guid quizId, string prompt, decimal points, int orderIndex)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new DomainException("Question prompt is required.");

        if (points <= 0)
            throw new DomainException("Question points must be greater than zero.");

        QuizId = quizId;
        Prompt = prompt.Trim();
        Points = points;
        OrderIndex = orderIndex;
    }

    public Guid QuizId { get; private set; }
    public string Prompt { get; private set; } = default!;
    public decimal Points { get; private set; }
    public int OrderIndex { get; private set; }

    public IReadOnlyCollection<QuizOption> Options => _options.AsReadOnly();

    public QuizOption AddOption(string text, bool isCorrect, int orderIndex)
    {
        var option = new QuizOption(Id, text, isCorrect, orderIndex);
        _options.Add(option);
        return option;
    }
}

public class QuizOption : BaseEntity
{
    private QuizOption() { }

    internal QuizOption(Guid questionId, string text, bool isCorrect, int orderIndex)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException("Option text is required.");

        QuestionId = questionId;
        Text = text.Trim();
        IsCorrect = isCorrect;
        OrderIndex = orderIndex;
    }

    public Guid QuestionId { get; private set; }
    public string Text { get; private set; } = default!;
    public bool IsCorrect { get; private set; }
    public int OrderIndex { get; private set; }
}

public class QuizAttempt : BaseEntity
{
    private QuizAttempt() { }

    internal QuizAttempt(
        Guid quizId,
        Guid studentId,
        int attemptNumber,
        decimal scorePoints,
        decimal maxPoints,
        decimal scorePercent,
        bool passed)
    {
        QuizId = quizId;
        StudentId = studentId;
        AttemptNumber = attemptNumber;
        ScorePoints = scorePoints;
        MaxPoints = maxPoints;
        ScorePercent = scorePercent;
        Passed = passed;
        CompletedAt = DateTime.UtcNow;
    }

    public Guid QuizId { get; private set; }
    public Guid StudentId { get; private set; }
    public int AttemptNumber { get; private set; }
    public decimal ScorePoints { get; private set; }
    public decimal MaxPoints { get; private set; }
    public decimal ScorePercent { get; private set; }
    public bool Passed { get; private set; }
    public DateTime CompletedAt { get; private set; }
}
