using EduLink.Domain.Common;

namespace EduLink.Domain.Community.Aggregates;

public enum CommunityRole
{
    Member = 0,
    Moderator = 1,
    Admin = 2
}

public class CommunityGroup : AuditableEntity
{
    private CommunityGroup() { }

    public CommunityGroup(
        string name,
        string slug,
        string description,
        Guid createdById,
        bool isPublic = true)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Community name is required.");
        if (string.IsNullOrWhiteSpace(slug))
            throw new DomainException("Community slug is required.");
        if (createdById == Guid.Empty)
            throw new DomainException("Creator is required.");

        Name = name.Trim();
        Slug = slug.Trim().ToLowerInvariant();
        Description = description?.Trim() ?? string.Empty;
        CreatedById = createdById;
        IsPublic = isPublic;
    }

    public string Name { get; private set; } = default!;
    public string Slug { get; private set; } = default!;
    public string Description { get; private set; } = string.Empty;
    public bool IsPublic { get; private set; } = true;
    public Guid CreatedById { get; private set; }

    public void UpdateDetails(string name, string description, bool isPublic)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Community name is required.");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        IsPublic = isPublic;
        MarkUpdated();
    }
}
