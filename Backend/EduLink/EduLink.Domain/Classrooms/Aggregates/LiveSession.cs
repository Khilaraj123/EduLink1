using EduLink.Domain.Common;

namespace EduLink.Domain.Classrooms.Aggregates;

public class LiveSession : AuditableEntity
{
    private readonly List<SessionAttendance> _attendanceRecords = new();

    private LiveSession()
    {
    }

    internal LiveSession(
        Guid classroomId,
        DateTime scheduledAt,
        string title = "Live Class Session",
        string? description = null,
        bool allowImmediate = false)
    {
        if (classroomId == Guid.Empty)
            throw new DomainException("Classroom is required.");

        if (!allowImmediate && scheduledAt <= DateTime.UtcNow)
            throw new DomainException("Session must be scheduled in the future.");

        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Session title is required.");

        ClassroomId = classroomId;
        ScheduledAt = scheduledAt;
        Title = title.Trim();
        Description = description?.Trim();
        MeetingRoomId = $"edulink-{Guid.NewGuid():N}"[..24];
    }

    public Guid ClassroomId { get; private set; }
    public string Title { get; private set; } = "Live Class Session";
    public string? Description { get; private set; }
    public string MeetingRoomId { get; private set; } = default!;
    public DateTime ScheduledAt { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? EndedAt { get; private set; }
    public string? RecordingUrl { get; private set; }
    public int AttendeeCount { get; private set; }
    public IReadOnlyCollection<SessionAttendance> AttendanceRecords => _attendanceRecords.AsReadOnly();

    public void UpdateDetails(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Session title is required.");

        Title = title.Trim();
        Description = description?.Trim();
        MarkUpdated();
    }

    public SessionAttendance RecordJoin(Guid studentId)
    {
        if (!StartedAt.HasValue)
            throw new DomainException("Session has not started yet.");

        if (EndedAt.HasValue)
            throw new DomainException("Session has already ended.");

        var existing = _attendanceRecords.FirstOrDefault(a => a.StudentId == studentId);
        if (existing is not null)
        {
            if (!existing.LeftAt.HasValue)
                return existing;

            existing.RecordRejoin();
            return existing;
        }

        var record = new SessionAttendance(Id, studentId);
        _attendanceRecords.Add(record);
        AttendeeCount = _attendanceRecords.Count;
        return record;
    }

    public void RecordLeave(Guid studentId)
    {
        var existing = _attendanceRecords.FirstOrDefault(a => a.StudentId == studentId);
        existing?.RecordLeave();
    }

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