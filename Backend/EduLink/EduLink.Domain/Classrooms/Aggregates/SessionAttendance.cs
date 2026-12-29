using EduLink.Domain.Common;

namespace EduLink.Domain.Classrooms.Aggregates;

public class SessionAttendance : BaseEntity
{
    private SessionAttendance() { }

    internal SessionAttendance(Guid liveSessionId, Guid studentId)
    {
        if (liveSessionId == Guid.Empty)
            throw new DomainException("Live session is required.");

        if (studentId == Guid.Empty)
            throw new DomainException("Student is required.");

        LiveSessionId = liveSessionId;
        StudentId = studentId;
        JoinedAt = DateTime.UtcNow;
    }

    public Guid LiveSessionId { get; private set; }
    public Guid StudentId { get; private set; }
    public DateTime JoinedAt { get; private set; }
    public DateTime? LeftAt { get; private set; }
    public int DurationSeconds { get; private set; }

    public void RecordLeave()
    {
        var now = DateTime.UtcNow;
        LeftAt = now;
        DurationSeconds = Math.Max(0, (int)(now - JoinedAt).TotalSeconds);
    }

    public void RecordRejoin()
    {
        if (LeftAt.HasValue)
        {
            JoinedAt = DateTime.UtcNow;
            LeftAt = null;
        }
    }
}
