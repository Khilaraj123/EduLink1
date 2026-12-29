using EduLink.Domain.Assessments.Aggregates;
using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.UnitTest.Domain.Assessments;

public class RubricAndResubmissionTests
{
    private static Assignment CreateAssignment() =>
        new(Guid.NewGuid(), "Essay 1", "Write an essay", DateTime.UtcNow.AddDays(7), 100);

    [Fact]
    public void ConfigureResubmission_AllowsMultipleAttemptsAndTracksAttemptNumbers()
    {
        var assignment = CreateAssignment();
        assignment.ConfigureResubmission(true, 3);
        var studentId = Guid.NewGuid();

        var first = assignment.Submit(studentId, SubmissionType.Text, "Draft 1");
        var second = assignment.Submit(studentId, SubmissionType.Text, "Draft 2");

        Assert.Equal(1, first.AttemptNumber);
        Assert.Equal(2, second.AttemptNumber);
        Assert.False(first.IsDraft);
    }

    [Fact]
    public void Submit_ExceedingMaxAttempts_ThrowsDomainException()
    {
        var assignment = CreateAssignment();
        assignment.ConfigureResubmission(true, 2);
        var studentId = Guid.NewGuid();

        assignment.Submit(studentId, SubmissionType.Text, "Attempt 1");
        assignment.Submit(studentId, SubmissionType.Text, "Attempt 2");

        Assert.Throws<DomainException>(() =>
            assignment.Submit(studentId, SubmissionType.Text, "Attempt 3"));
    }

    [Fact]
    public void Submit_Draft_CanBeUpdatedAndFinalized()
    {
        var assignment = CreateAssignment();
        var studentId = Guid.NewGuid();

        var draft = assignment.Submit(studentId, SubmissionType.Text, "WIP", isDraft: true);
        Assert.True(draft.IsDraft);

        draft.UpdateDraftContent("Final text");
        draft.FinalizeSubmission(isLate: false);

        Assert.False(draft.IsDraft);
        Assert.Equal("Final text", draft.Content);
    }

    [Fact]
    public void GradeWithRubric_SumsCriteriaScoresAndSetsFeedback()
    {
        var assignment = CreateAssignment();
        var c1 = assignment.AddRubricCriterion("Clarity", "Clear writing", 40, 0);
        var c2 = assignment.AddRubricCriterion("Research", "Strong sources", 60, 1);

        var submission = assignment.Submit(Guid.NewGuid(), SubmissionType.Text, "Essay");
        submission.GradeWithRubric(
            assignment.RubricCriteria,
            [(c1.Id, 35m, "Good flow"), (c2.Id, 52m, "Solid citations")],
            "Well done overall");

        Assert.Equal(87m, submission.Score);
        Assert.Equal("Well done overall", submission.Feedback);
        Assert.Equal(2, submission.CriterionScores.Count);
    }

    [Fact]
    public void GradeWithRubric_PointsAboveCriterionMax_ThrowsDomainException()
    {
        var assignment = CreateAssignment();
        var c1 = assignment.AddRubricCriterion("Clarity", null, 20, 0);
        var submission = assignment.Submit(Guid.NewGuid(), SubmissionType.Text, "Essay");

        Assert.Throws<DomainException>(() =>
            submission.GradeWithRubric(assignment.RubricCriteria, [(c1.Id, 25m, null)], null));
    }
}
