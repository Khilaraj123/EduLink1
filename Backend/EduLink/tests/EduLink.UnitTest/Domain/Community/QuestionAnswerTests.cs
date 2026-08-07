using EduLink.Domain.Common;
using EduLink.Domain.Community.Aggregates;

namespace EduLink.UnitTest.Domain.Community;

public class QuestionTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var authorId = Guid.NewGuid();
        var scopeId = Guid.NewGuid();

        var question = new Question(
            authorId,
            "How does async work?",
            "Please explain async with examples.",
            scope: "Classroom",
            scopeId);

        Assert.NotEqual(Guid.Empty, question.Id);
        Assert.Equal(authorId, question.AuthorId);
        Assert.Equal("How does async work?", question.Title);
        Assert.Equal("Please explain async with examples.", question.Body);
        Assert.Equal("Classroom", question.Scope);
        Assert.Equal(scopeId, question.ScopeId);
        Assert.False(question.IsAnswered);
        Assert.Equal(0, question.UpVoteCount);
        Assert.Equal(0, question.DownVoteCount);
    }

    [Fact]
    public void Constructor_UsesGlobalScopeAndNullScopeIdByDefault()
    {
        var question = new Question(
            Guid.NewGuid(),
            "Title",
            "Body");

        Assert.Equal("Global", question.Scope);
        Assert.Null(question.ScopeId);
    }

    [Fact]
    public void Constructor_EmptyAuthorId_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() =>
            new Question(Guid.Empty, "Title", "Body"));

        Assert.Equal("Author is required", ex.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankTitle_ThrowsDomainException(string? title)
    {
        var ex = Assert.Throws<DomainException>(() =>
            new Question(Guid.NewGuid(), title!, "Body"));

        Assert.Equal("Question Title is required", ex.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankBody_ThrowsDomainException(string? body)
    {
        var ex = Assert.Throws<DomainException>(() =>
            new Question(Guid.NewGuid(), "Title", body!));

        Assert.Equal("Question Body is required", ex.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankScope_ThrowsDomainException(string? scope)
    {
        var ex = Assert.Throws<DomainException>(() =>
            new Question(Guid.NewGuid(), "Title", "Body", scope!));

        Assert.Equal("Scope is required.", ex.Message);
    }

    [Fact]
    public void Constructor_CollectionsStartEmpty()
    {
        var question = CreateQuestion();

        Assert.Empty(question.Tags);
        Assert.Empty(question.AttachmentIds);
        Assert.Empty(question.Answers);
    }

    [Fact]
    public void UpdateContent_UpdatesTitleAndBody()
    {
        var question = CreateQuestion();

        question.UpdateContent("New title", "New body");

        Assert.Equal("New title", question.Title);
        Assert.Equal("New body", question.Body);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateContent_BlankTitle_ThrowsDomainException(string? title)
    {
        var question = CreateQuestion();

        var ex = Assert.Throws<DomainException>(() =>
            question.UpdateContent(title!, "Body"));

        Assert.Equal("Question title is required.", ex.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateContent_BlankBody_ThrowsDomainException(string? body)
    {
        var question = CreateQuestion();

        var ex = Assert.Throws<DomainException>(() =>
            question.UpdateContent("Title", body!));

        Assert.Equal("Question body is required.", ex.Message);
    }

    [Fact]
    public void AddTag_AddsTagToCollection()
    {
        var question = CreateQuestion();

        question.AddTag("C#");
        question.AddTag("async");

        Assert.Equal(2, question.Tags.Count);
        Assert.Contains("C#", question.Tags);
        Assert.Contains("async", question.Tags);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddTag_BlankTag_ThrowsDomainException(string? tag)
    {
        var question = CreateQuestion();

        var ex = Assert.Throws<DomainException>(() => question.AddTag(tag!));

        Assert.Equal("Tag cannot be empty.", ex.Message);
    }

    [Fact]
    public void AddTag_DuplicateTag_ThrowsDomainException()
    {
        var question = CreateQuestion();
        question.AddTag("C#");

        var ex = Assert.Throws<DomainException>(() => question.AddTag("C#"));

        Assert.Equal("Tag 'C#' already exists.", ex.Message);
    }

    [Fact]
    public void AddTag_DuplicateTagIsCaseInsensitive()
    {
        var question = CreateQuestion();
        question.AddTag("csharp");

        Assert.Throws<DomainException>(() => question.AddTag("CSHARP"));
    }

    [Fact]
    public void RemoveTag_RemovesTagFromCollection()
    {
        var question = CreateQuestion();
        question.AddTag("C#");
        question.AddTag("async");

        question.RemoveTag("C#");

        var tag = Assert.Single(question.Tags);
        Assert.Equal("async", tag);
    }

    [Fact]
    public void RemoveTag_IsCaseInsensitive()
    {
        var question = CreateQuestion();
        question.AddTag("C#");

        question.RemoveTag("c#");

        Assert.Empty(question.Tags);
    }

    [Fact]
    public void RemoveTag_NonExistentTag_ThrowsDomainException()
    {
        var question = CreateQuestion();

        var ex = Assert.Throws<DomainException>(() =>
            question.RemoveTag("missing"));

        Assert.Equal("Tag 'missing' not found.", ex.Message);
    }

    [Fact]
    public void UpVote_IncrementsUpVoteCount()
    {
        var question = CreateQuestion();

        question.UpVote();
        question.UpVote();
        question.UpVote();

        Assert.Equal(3, question.UpVoteCount);
        Assert.Equal(0, question.DownVoteCount);
    }

    [Fact]
    public void DownVote_IncrementsDownVoteCount()
    {
        var question = CreateQuestion();

        question.DownVote();

        Assert.Equal(1, question.DownVoteCount);
        Assert.Equal(0, question.UpVoteCount);
    }

    [Fact]
    public void AddAttachment_AddsAttachmentId()
    {
        var question = CreateQuestion();
        var attachmentId = Guid.NewGuid();

        question.AddAttachment(attachmentId);

        var single = Assert.Single(question.AttachmentIds);
        Assert.Equal(attachmentId, single);
    }

    [Fact]
    public void AddAttachment_EmptyGuid_ThrowsDomainException()
    {
        var question = CreateQuestion();

        var ex = Assert.Throws<DomainException>(() =>
            question.AddAttachment(Guid.Empty));

        Assert.Equal("Attachment is required.", ex.Message);
    }

    [Fact]
    public void AddAttachment_DuplicateAttachmentId_IsIgnored()
    {
        var question = CreateQuestion();
        var attachmentId = Guid.NewGuid();

        question.AddAttachment(attachmentId);
        question.AddAttachment(attachmentId);

        var single = Assert.Single(question.AttachmentIds);
        Assert.Equal(attachmentId, single);
    }

    [Fact]
    public void PostAnswer_AddsAnswerAndReturnsIt()
    {
        var question = CreateQuestion();
        var authorId = Guid.NewGuid();

        var answer = question.PostAnswer(authorId, "Here is my answer.");

        Assert.NotNull(answer);
        Assert.Equal(question.Id, answer.QuestionId);
        Assert.Equal(authorId, answer.AuthorId);
        Assert.Equal("Here is my answer.", answer.Body);

        var stored = Assert.Single(question.Answers);
        Assert.Same(answer, stored);
    }

    [Fact]
    public void PostAnswer_OnDeletedQuestion_ThrowsDomainException()
    {
        var question = CreateQuestion();
        question.IsDeleted = true;

        var ex = Assert.Throws<DomainException>(() =>
            question.PostAnswer(Guid.NewGuid(), "Answer"));

        Assert.Equal("Cannot answer a deleted question.", ex.Message);
    }

    [Fact]
    public void AcceptingAnswer_FromAnyQuestion_MarksQuestionAsAnswered()
    {
        var question = CreateQuestion();
        var answer = question.PostAnswer(Guid.NewGuid(), "Answer body");

        answer.Accept(question);

        Assert.True(question.IsAnswered);
        Assert.True(answer.IsAccepted);
    }

    private static Question CreateQuestion() =>
        new(Guid.NewGuid(), "What is C#?", "Explain the basics of C#.");
}

public class AnswerTests
{
    [Fact]
    public void PostAnswer_CreatesAnswerWithDefaultState()
    {
        var question = CreateQuestion();
        var authorId = Guid.NewGuid();

        var answer = question.PostAnswer(authorId, "My answer.");

        Assert.NotEqual(Guid.Empty, answer.Id);
        Assert.Equal(question.Id, answer.QuestionId);
        Assert.Equal(authorId, answer.AuthorId);
        Assert.Equal("My answer.", answer.Body);
        Assert.False(answer.IsAccepted);
        Assert.Equal(0, answer.UpVoteCount);
        Assert.False(question.IsAnswered);
    }

    [Fact]
    public void UpdateBody_UpdatesBody()
    {
        var answer = CreateAnswer();

        answer.UpdateBody("Updated answer body.");

        Assert.Equal("Updated answer body.", answer.Body);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateBody_BlankBody_ThrowsDomainException(string? body)
    {
        var answer = CreateAnswer();

        var ex = Assert.Throws<DomainException>(() => answer.UpdateBody(body!));

        Assert.Equal("Answer Body is required", ex.Message);
    }

    [Fact]
    public void UpVote_IncrementsUpVoteCount()
    {
        var answer = CreateAnswer();

        answer.UpVote();
        answer.UpVote();

        Assert.Equal(2, answer.UpVoteCount);
    }

    [Fact]
    public void Accept_SetsIsAcceptedAndMarksQuestionAnswered()
    {
        var question = CreateQuestion();
        var answer = question.PostAnswer(Guid.NewGuid(), "The answer.");

        answer.Accept(question);

        Assert.True(answer.IsAccepted);
        Assert.True(question.IsAnswered);
    }

    [Fact]
    public void Accept_AnswerFromDifferentQuestion_ThrowsDomainException()
    {
        var question = CreateQuestion();
        var otherQuestion = CreateQuestion();
        var answer = question.PostAnswer(Guid.NewGuid(), "The answer.");

        var ex = Assert.Throws<DomainException>(() =>
            answer.Accept(otherQuestion));

        Assert.Equal("Answer does not belong to this question.", ex.Message);
    }

    [Fact]
    public void Accept_AlreadyAcceptedAnswer_ThrowsDomainException()
    {
        var question = CreateQuestion();
        var answer = question.PostAnswer(Guid.NewGuid(), "The answer.");
        answer.Accept(question);

        var ex = Assert.Throws<DomainException>(() =>
            answer.Accept(question));

        Assert.Equal("Answer is already accepted.", ex.Message);
    }

    [Fact]
    public void Accept_WhenQuestionAlreadyHasAcceptedAnswer_ThrowsDomainException()
    {
        var question = CreateQuestion();
        var accepted = question.PostAnswer(Guid.NewGuid(), "Accepted answer.");
        var other = question.PostAnswer(Guid.NewGuid(), "Another answer.");
        accepted.Accept(question);

        var ex = Assert.Throws<DomainException>(() =>
            other.Accept(question));

        Assert.Equal("Question already has an accepted answer.", ex.Message);
    }

    [Fact]
    public void Accept_OnlyMarksTheAcceptedAnswer()
    {
        var question = CreateQuestion();
        var first = question.PostAnswer(Guid.NewGuid(), "First answer.");
        var second = question.PostAnswer(Guid.NewGuid(), "Second answer.");

        second.Accept(question);

        Assert.True(second.IsAccepted);
        Assert.False(first.IsAccepted);
        Assert.True(question.IsAnswered);
    }

    private static Answer CreateAnswer()
    {
        var question = CreateQuestion();
        return question.PostAnswer(Guid.NewGuid(), "The answer.");
    }

    private static Question CreateQuestion() =>
        new(Guid.NewGuid(), "What is C#?", "Explain the basics of C#.");
}
