using EduLink.Domain.Common;

namespace EduLink.Domain.Classrooms.Aggregates;

public class Classroom : SoftDeleteEntity
{
    private readonly List<LiveSession> _liveSessions = new();

    private Classroom()
    {
        // EF Core
    }

    public Classroom(
        string name,
        string inviteCode,
        Guid instructorId,
        Guid? courseId = null,
        string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Classroom name is required.");

        if (string.IsNullOrWhiteSpace(inviteCode))
            throw new DomainException("Invite code is required.");

        if (instructorId == Guid.Empty)
            throw new DomainException("Instructor is required.");

        Name = name;
        InviteCode = inviteCode;
        InstructorId = instructorId;
        CourseId = courseId;
        Description = description;
        IsActive = true;
    }

    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public string InviteCode { get; private set; } = default!;
    public Guid InstructorId { get; private set; }
    public Guid? CourseId { get; private set; }
    public bool IsActive { get; private set; }

    public IReadOnlyCollection<LiveSession> LiveSessions => _liveSessions.AsReadOnly();

    public void UpdateDetails(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Classroom name is required.");

        Name = name;
        Description = description;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("Classroom is already inactive.");

        IsActive = false;
    }

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("Classroom is already active.");

        IsActive = true;
    }

    public LiveSession ScheduleSession(DateTime scheduledAt)
    {
        return ScheduleSession(scheduledAt, "Live Class Session", null, false);
    }

    public LiveSession ScheduleSession(
        DateTime scheduledAt,
        string title,
        string? description = null,
        bool startImmediately = false)
    {
        if (!IsActive)
            throw new DomainException("Cannot schedule a session in an inactive classroom.");

        if (!startImmediately && scheduledAt <= DateTime.UtcNow)
            throw new DomainException("Session must be scheduled in the future.");

        var session = new LiveSession(Id, scheduledAt, title, description, allowImmediate: startImmediately);
        if (startImmediately)
        {
            session.Start();
        }
        _liveSessions.Add(session);
        return session;
    }
}