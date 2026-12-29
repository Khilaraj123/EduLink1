using EduLink.Domain.Common;

namespace EduLink.Domain.Profiles.Aggregates;

public class ProfileProject : BaseEntity
{
    private ProfileProject() { }

    public ProfileProject(Guid userId, string title, string description, string? projectUrl = null, string? techTags = null)
    {
        if (userId == Guid.Empty) throw new DomainException("User is required.");
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Project title is required.");
        if (string.IsNullOrWhiteSpace(description)) throw new DomainException("Project description is required.");

        UserId = userId;
        Title = title.Trim();
        Description = description.Trim();
        ProjectUrl = string.IsNullOrWhiteSpace(projectUrl) ? null : projectUrl.Trim();
        TechTags = techTags?.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    public Guid UserId { get; private set; }
    public string Title { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public string? ProjectUrl { get; private set; }
    public string? TechTags { get; private set; }
    public DateTime CreatedAt { get; private set; }
}

public class SkillEndorsement : BaseEntity
{
    private SkillEndorsement() { }

    public SkillEndorsement(Guid profileUserId, Guid endorserUserId, string skillName)
    {
        if (profileUserId == Guid.Empty || endorserUserId == Guid.Empty)
            throw new DomainException("Valid user IDs are required.");
        if (profileUserId == endorserUserId)
            throw new DomainException("You cannot endorse your own skill.");
        if (string.IsNullOrWhiteSpace(skillName))
            throw new DomainException("Skill name is required.");

        ProfileUserId = profileUserId;
        EndorserUserId = endorserUserId;
        SkillName = skillName.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    public Guid ProfileUserId { get; private set; }
    public Guid EndorserUserId { get; private set; }
    public string SkillName { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }
}

public class DirectMessage : BaseEntity
{
    private DirectMessage() { }

    public DirectMessage(Guid senderId, Guid recipientId, string body)
    {
        if (senderId == Guid.Empty || recipientId == Guid.Empty)
            throw new DomainException("Sender and recipient are required.");
        if (senderId == recipientId)
            throw new DomainException("Cannot send a direct message to yourself.");
        if (string.IsNullOrWhiteSpace(body))
            throw new DomainException("Message body cannot be empty.");
        if (body.Length > 4000)
            throw new DomainException("Message body cannot exceed 4000 characters.");

        SenderId = senderId;
        RecipientId = recipientId;
        Body = body.Trim();
        SentAt = DateTime.UtcNow;
    }

    public Guid SenderId { get; private set; }
    public Guid RecipientId { get; private set; }
    public string Body { get; private set; } = default!;
    public DateTime SentAt { get; private set; }
    public DateTime? ReadAt { get; private set; }

    public void MarkAsRead()
    {
        if (!ReadAt.HasValue)
            ReadAt = DateTime.UtcNow;
    }
}
