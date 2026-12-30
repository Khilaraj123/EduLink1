using EduLink.Domain.Common;
using EduLink.Domain.Profiles.Events;
using EduLink.Domain.SharedKernel.Enums;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.Domain.Profiles.Aggregates;

public class UserProfile : AuditableEntity
{
    private readonly List<Skill> _skills = new();
    private readonly List<UserProfileLink> _links = new();

    private UserProfile()
    {
        // EF Core
    }

    public UserProfile(Guid userId, string? headline = null, string? location = null)
    {
        if (userId == Guid.Empty)
            throw new DomainException("User is required.");

        UserId = userId;
        Headline = headline;
        Location = location;
    }

    public Guid UserId { get; private set; }
    public string? Headline { get; private set; }
    public string? Location { get; private set; }
    public bool IsPublic { get; private set; } = true;

    public IReadOnlyCollection<Skill> Skills => _skills.AsReadOnly();
    public IReadOnlyCollection<UserProfileLink> Links => _links.AsReadOnly();

    public void UpdateDetails(string? headline, string? location)
    {
        Headline = headline;
        Location = location;

        AddDomainEvent(new ProfileUpdatedEvent(Id, UserId));
    }

    public void SetVisibility(bool isPublic)
    {
        IsPublic = isPublic;
        MarkUpdated();
    }

    public void AddSkill(Skill skill)
    {
        if (skill is null)
            throw new DomainException("Skill is required.");

        if (_skills.Any(s => s == skill))
            throw new DomainException($"Skill '{skill}' already exists on this profile.");

        _skills.Add(skill);

        AddDomainEvent(new SkillAddedEvent(Id, UserId, skill.ToString()!));
    }

    public void RemoveSkill(Skill skill)
    {
        if (skill is null)
            throw new DomainException("Skill is required.");

        var existing = _skills.FirstOrDefault(s => s == skill)
            ?? throw new DomainException($"Skill '{skill}' not found on this profile.");

        _skills.Remove(existing);
    }

    public UserProfileLink AddLink(
        SocialPlatform platform,
        string url,
        int orderIndex,
        string? displayName = null)
    {
        if (_links.Any(l => l.Platform == platform))
            throw new DomainException($"A link for {platform} already exists on this profile.");

        if (_links.Any(l => l.OrderIndex == orderIndex))
            throw new DomainException($"A link with order index {orderIndex} already exists.");

        var link = new UserProfileLink(Id, platform, url, orderIndex, displayName);
        _links.Add(link);
        return link;
    }

    public void RemoveLink(Guid linkId)
    {
        var link = _links.FirstOrDefault(l => l.Id == linkId)
            ?? throw new DomainException("Link not found on this profile.");

        _links.Remove(link);
    }
}