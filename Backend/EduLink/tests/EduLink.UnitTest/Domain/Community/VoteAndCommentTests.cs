using EduLink.Domain.Common;
using EduLink.Domain.Community.Aggregates;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.UnitTest.Domain.Community;

public class VoteAndCommentTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void Vote_Constructor_SetsValidProperties(int value)
    {
        var userId = Guid.NewGuid();
        var targetId = Guid.NewGuid();

        var vote = new Vote(userId, VoteTargetType.Question, targetId, value);

        Assert.Equal(userId, vote.UserId);
        Assert.Equal(VoteTargetType.Question, vote.TargetType);
        Assert.Equal(targetId, vote.TargetId);
        Assert.Equal(value, vote.Value);
        Assert.Null(vote.UpdatedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(-2)]
    public void Vote_Constructor_InvalidValue_ThrowsDomainException(int value)
    {
        Assert.Throws<DomainException>(() =>
            new Vote(Guid.NewGuid(), VoteTargetType.Question, Guid.NewGuid(), value));
    }

    [Fact]
    public void Vote_UpdateValue_SwitchesVoteAndSetsUpdatedAt()
    {
        var vote = new Vote(Guid.NewGuid(), VoteTargetType.Answer, Guid.NewGuid(), 1);

        vote.UpdateValue(-1);

        Assert.Equal(-1, vote.Value);
        Assert.NotNull(vote.UpdatedAt);
    }

    [Fact]
    public void Vote_UpdateValue_SameValue_ThrowsDomainException()
    {
        var vote = new Vote(Guid.NewGuid(), VoteTargetType.Answer, Guid.NewGuid(), 1);

        Assert.Throws<DomainException>(() => vote.UpdateValue(1));
    }

    [Fact]
    public void Comment_Constructor_TrimsAndSetsProperties()
    {
        var authorId = Guid.NewGuid();
        var targetId = Guid.NewGuid();

        var comment = new Comment(authorId, VoteTargetType.Question, targetId, "  Great question!  ");

        Assert.Equal(authorId, comment.AuthorId);
        Assert.Equal(VoteTargetType.Question, comment.TargetType);
        Assert.Equal(targetId, comment.TargetId);
        Assert.Equal("Great question!", comment.Body);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Comment_Constructor_BlankBody_ThrowsDomainException(string? body)
    {
        Assert.Throws<DomainException>(() =>
            new Comment(Guid.NewGuid(), VoteTargetType.Answer, Guid.NewGuid(), body!));
    }

    [Fact]
    public void Comment_Constructor_TooLongBody_ThrowsDomainException()
    {
        var longBody = new string('a', 2001);

        Assert.Throws<DomainException>(() =>
            new Comment(Guid.NewGuid(), VoteTargetType.Question, Guid.NewGuid(), longBody));
    }

    [Fact]
    public void Question_RemoveVotes_DecrementsSafelyWithoutGoingNegative()
    {
        var question = new Question(Guid.NewGuid(), "Title", "Body");

        question.RemoveUpVote();
        question.RemoveDownVote();
        Assert.Equal(0, question.UpVoteCount);
        Assert.Equal(0, question.DownVoteCount);

        question.UpVote();
        question.DownVote();
        question.RemoveUpVote();
        question.RemoveDownVote();
        Assert.Equal(0, question.UpVoteCount);
        Assert.Equal(0, question.DownVoteCount);
    }

    [Fact]
    public void Answer_DownVoteAndRemoveVotes_UpdatesSafely()
    {
        var question = new Question(Guid.NewGuid(), "Title", "Body");
        var answer = question.PostAnswer(Guid.NewGuid(), "Answer body");

        answer.UpVote();
        answer.DownVote();
        Assert.Equal(1, answer.UpVoteCount);
        Assert.Equal(1, answer.DownVoteCount);

        answer.RemoveUpVote();
        answer.RemoveDownVote();
        answer.RemoveDownVote();
        Assert.Equal(0, answer.UpVoteCount);
        Assert.Equal(0, answer.DownVoteCount);
    }
}
