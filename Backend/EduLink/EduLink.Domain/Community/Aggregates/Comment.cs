using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Domain.Community.Aggregates;

public class Comment : SoftDeleteEntity
{
    private Comment() { }

    public Comment(Guid authorId, VoteTargetType targetType, Guid targetId, string body)
    {
        if (authorId == Guid.Empty)
            throw new DomainException("Author is required.");

        if (targetId == Guid.Empty)
            throw new DomainException("Target ID is required.");

        if (string.IsNullOrWhiteSpace(body))
            throw new DomainException("Comment body is required.");

        if (body.Length > 2000)
            throw new DomainException("Comment body cannot exceed 2000 characters.");

        AuthorId = authorId;
        TargetType = targetType;
        TargetId = targetId;
        Body = body.Trim();
    }

    public Guid AuthorId { get; private set; }
    public VoteTargetType TargetType { get; private set; }
    public Guid TargetId { get; private set; }
    public string Body { get; private set; } = default!;

    public void UpdateBody(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
            throw new DomainException("Comment body is required.");

        if (body.Length > 2000)
            throw new DomainException("Comment body cannot exceed 2000 characters.");

        Body = body.Trim();
        MarkUpdated();
    }
}
