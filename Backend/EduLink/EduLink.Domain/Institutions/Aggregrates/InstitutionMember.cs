using EduLink.Domain.Common;

namespace EduLink.Domain.Institutions.Aggregrates;

public enum InstitutionRole
{
    Learner = 0,
    Instructor = 1,
    InstitutionAdmin = 2
}

public class InstitutionMember : BaseEntity
{
    private InstitutionMember() { }

    public InstitutionMember(Guid institutionId, Guid userId, InstitutionRole role)
    {
        if (institutionId == Guid.Empty)
            throw new DomainException("Institution is required.");

        if (userId == Guid.Empty)
            throw new DomainException("User is required.");

        InstitutionId = institutionId;
        UserId = userId;
        Role = role;
        JoinedAt = DateTime.UtcNow;
    }

    public Guid InstitutionId { get; private set; }
    public Guid UserId { get; private set; }
    public InstitutionRole Role { get; private set; }
    public DateTime JoinedAt { get; private set; }

    public void ChangeRole(InstitutionRole newRole)
    {
        Role = newRole;
    }
}

public class Cohort : SoftDeleteEntity
{
    private readonly List<CohortMember> _members = new();

    private Cohort() { }

    public Cohort(Guid institutionId, string name, string? description = null)
    {
        if (institutionId == Guid.Empty)
            throw new DomainException("Institution is required.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Cohort name is required.");

        InstitutionId = institutionId;
        Name = name.Trim();
        Description = description?.Trim();
    }

    public Guid InstitutionId { get; private set; }
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public IReadOnlyCollection<CohortMember> Members => _members.AsReadOnly();

    public CohortMember AddMember(Guid userId)
    {
        if (_members.Any(m => m.UserId == userId))
            throw new DomainException("User is already a member of this cohort.");

        var member = new CohortMember(Id, userId);
        _members.Add(member);
        return member;
    }

    public void RemoveMember(Guid userId)
    {
        var member = _members.FirstOrDefault(m => m.UserId == userId)
            ?? throw new DomainException("User is not a member of this cohort.");
        _members.Remove(member);
    }
}

public class CohortMember : BaseEntity
{
    private CohortMember() { }

    internal CohortMember(Guid cohortId, Guid userId)
    {
        CohortId = cohortId;
        UserId = userId;
        AddedAt = DateTime.UtcNow;
    }

    public Guid CohortId { get; private set; }
    public Guid UserId { get; private set; }
    public DateTime AddedAt { get; private set; }
}
