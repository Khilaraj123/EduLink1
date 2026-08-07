using EduLink.Domain.Common;

namespace EduLink.Domain.Classrooms.Aggregates;

public class LiveSession : AuditableEntity
{
    private LiveSession()
    {
    }

    internal LiveSession(Guid classroomId, DateTime scheduledAt)
    {
        if (classroomId == Guid.Empty)
            throw new DomainException("Classroom is required.");

        if (scheduledAt <= DateTime.UtcNow)
            throw new DomainException("Session must be scheduled in the future.");

        ClassroomId = classroomId;
        ScheduledAt = scheduledAt;
    }

    public Guid ClassroomId { get; private set; }
    public DateTime ScheduledAt { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? EndedAt { get; private set; }
    public string? RecordingUrl { get; private set; }
    public int AttendeeCount { get; private set; }

    public void Start()
    {
        if (StartedAt.HasValue)
            throw new DomainException("Session has already started.");

        StartedAt = DateTime.UtcNow;
    }

    public void End(int attendeeCount)
    {
        if (!StartedAt.HasValue)
            throw new DomainException("Session has not started yet.");

        if (EndedAt.HasValue)
            throw new DomainException("Session has already ended.");

        if (attendeeCount < 0)
            throw new DomainException("Attendee count cannot be negative.");

        EndedAt = DateTime.UtcNow;
        AttendeeCount = attendeeCount;
    }

    public void SetRecordingUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new DomainException("Recording URL is required.");

        if (!EndedAt.HasValue)
            throw new DomainException("Cannot attach a recording to a session that has not ended.");

        RecordingUrl = url;
    }
}