using EduLink.Domain.Common;
using EduLink.Domain.Community.Aggregates;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.UnitTest.Domain.Community;

public class ReputationTransactionTests
{
    [Fact]
    public void Constructor_ValidInputs_SetsProperties()
    {
        var userId = Guid.NewGuid();
        var sourceId = Guid.NewGuid();

        var tx = new ReputationTransaction(userId, 15, ReputationReason.AnswerAccepted, "Answer", sourceId);

        Assert.Equal(userId, tx.UserId);
        Assert.Equal(15, tx.Points);
        Assert.Equal(ReputationReason.AnswerAccepted, tx.Reason);
        Assert.Equal("Answer", tx.SourceType);
        Assert.Equal(sourceId, tx.SourceId);
    }

    [Fact]
    public void Constructor_ZeroPoints_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new ReputationTransaction(Guid.NewGuid(), 0, ReputationReason.AnswerUpVoted, "Answer", Guid.NewGuid()));
    }

    [Fact]
    public void Constructor_EmptyUserId_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new ReputationTransaction(Guid.Empty, 10, ReputationReason.AnswerUpVoted, "Answer", Guid.NewGuid()));
    }

    [Fact]
    public void Constructor_NegativePoints_AllowedForDownvotes()
    {
        var tx = new ReputationTransaction(Guid.NewGuid(), -2, ReputationReason.QuestionDownVoted, "Question", Guid.NewGuid());
        Assert.Equal(-2, tx.Points);
    }
}
