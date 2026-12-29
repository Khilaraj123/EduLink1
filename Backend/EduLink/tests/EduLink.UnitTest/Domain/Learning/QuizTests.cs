using EduLink.Domain.Common;
using EduLink.Domain.Learning.Aggregates;

namespace EduLink.UnitTest.Domain.Learning;

public class QuizTests
{
    [Fact]
    public void SubmitAttempt_AutoGradesAndMarksPassedWhenAboveThreshold()
    {
        var quiz = new Quiz(Guid.NewGuid(), "Module 1 Quiz", passingScorePercent: 70m, maxAttempts: 2);
        var q1 = quiz.AddQuestion("2 + 2?", 50m, 0);
        var q1Correct = q1.AddOption("4", true, 0);
        q1.AddOption("5", false, 1);

        var q2 = quiz.AddQuestion("3 + 3?", 50m, 1);
        var q2Correct = q2.AddOption("6", true, 0);
        q2.AddOption("7", false, 1);

        var attempt = quiz.SubmitAttempt(Guid.NewGuid(), new Dictionary<Guid, Guid>
        {
            [q1.Id] = q1Correct.Id,
            [q2.Id] = q2Correct.Id
        });

        Assert.Equal(1, attempt.AttemptNumber);
        Assert.Equal(100m, attempt.ScorePercent);
        Assert.True(attempt.Passed);
    }

    [Fact]
    public void SubmitAttempt_BelowThreshold_MarksFailed()
    {
        var quiz = new Quiz(Guid.NewGuid(), "Module 1 Quiz", passingScorePercent: 70m, maxAttempts: 2);
        var q1 = quiz.AddQuestion("2 + 2?", 50m, 0);
        var q1Correct = q1.AddOption("4", true, 0);
        var q1Wrong = q1.AddOption("5", false, 1);

        var attempt = quiz.SubmitAttempt(Guid.NewGuid(), new Dictionary<Guid, Guid>
        {
            [q1.Id] = q1Wrong.Id
        });

        Assert.Equal(0m, attempt.ScorePercent);
        Assert.False(attempt.Passed);
    }

    [Fact]
    public void SubmitAttempt_ExceedingMaxAttempts_ThrowsDomainException()
    {
        var quiz = new Quiz(Guid.NewGuid(), "Strict Quiz", maxAttempts: 1);
        var q1 = quiz.AddQuestion("Q?", 10m, 0);
        var opt = q1.AddOption("Yes", true, 0);
        var studentId = Guid.NewGuid();

        quiz.SubmitAttempt(studentId, new Dictionary<Guid, Guid> { [q1.Id] = opt.Id });

        Assert.Throws<DomainException>(() =>
            quiz.SubmitAttempt(studentId, new Dictionary<Guid, Guid> { [q1.Id] = opt.Id }));
    }
}
