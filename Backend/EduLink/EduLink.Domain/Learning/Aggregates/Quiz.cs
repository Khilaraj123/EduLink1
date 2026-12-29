using EduLink.Domain.Common;

namespace EduLink.Domain.Learning.Aggregates;

public class Quiz : AuditableEntity
{
    private readonly List<QuizQuestion> _questions = new();
    private readonly List<QuizAttempt> _attempts = new();

    private Quiz() { }

    public Quiz(
        Guid courseId,
        string title,
        decimal passingScorePercent = 70m,
        int maxAttempts = 3,
        Guid? lessonId = null,
        int? timeLimitMinutes = null)
    {
        if (courseId == Guid.Empty)
            throw new DomainException("Course is required.");

        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Quiz title is required.");

        if (passingScorePercent is < 0 or > 100)
            throw new DomainException("Passing score percent must be between 0 and 100.");

        if (maxAttempts < 1)
            throw new DomainException("Max attempts must be at least 1.");

        if (timeLimitMinutes.HasValue && timeLimitMinutes.Value <= 0)
            throw new DomainException("Time limit must be greater than zero minutes.");

        CourseId = courseId;
        LessonId = lessonId;
        Title = title.Trim();
        PassingScorePercent = passingScorePercent;
        MaxAttempts = maxAttempts;
        TimeLimitMinutes = timeLimitMinutes;
    }

    public Guid CourseId { get; private set; }
    public Guid? LessonId { get; private set; }
    public string Title { get; private set; } = default!;
    public decimal PassingScorePercent { get; private set; }
    public int MaxAttempts { get; private set; }
    public int? TimeLimitMinutes { get; private set; }

    public IReadOnlyCollection<QuizQuestion> Questions => _questions.AsReadOnly();
    public IReadOnlyCollection<QuizAttempt> Attempts => _attempts.AsReadOnly();

    public QuizQuestion AddQuestion(string prompt, decimal points, int orderIndex)
    {
        var question = new QuizQuestion(Id, prompt, points, orderIndex);
        _questions.Add(question);
        MarkUpdated();
        return question;
    }

    public QuizAttempt SubmitAttempt(
        Guid studentId,
        IReadOnlyDictionary<Guid, Guid> selectedOptionByQuestionId)
    {
        if (studentId == Guid.Empty)
            throw new DomainException("Student is required.");

        if (_questions.Count == 0)
            throw new DomainException("Cannot submit an attempt for a quiz with no questions.");

        var priorAttempts = _attempts.Count(a => a.StudentId == studentId);
        if (priorAttempts >= MaxAttempts)
            throw new DomainException($"Maximum quiz attempts ({MaxAttempts}) reached.");

        decimal maxPoints = _questions.Sum(q => q.Points);
        decimal earnedPoints = 0;

        foreach (var question in _questions)
        {
            if (selectedOptionByQuestionId.TryGetValue(question.Id, out var optionId))
            {
                var option = question.Options.FirstOrDefault(o => o.Id == optionId);
                if (option is { IsCorrect: true })
                {
                    earnedPoints += question.Points;
                }
            }
        }

        var scorePercent = maxPoints > 0 ? Math.Round(earnedPoints / maxPoints * 100m, 2) : 0m;
        var passed = scorePercent >= PassingScorePercent;

        var attempt = new QuizAttempt(
            Id,
            studentId,
            priorAttempts + 1,
            earnedPoints,
            maxPoints,
            scorePercent,
            passed);

        _attempts.Add(attempt);
        return attempt;
    }
}
