using EduLink.Domain.Common;

namespace EduLink.Domain.Classrooms.Aggregates;

public class ClassroomMember : BaseEntity
{
    private ClassroomMember()
    {
        // EF Core
    }

    public ClassroomMember(Guid classroomId, Guid userId, string role = "student")
    {
        if (classroomId == Guid.Empty)
            throw new DomainException("Classroom is required.");

        if (userId == Guid.Empty)
            throw new DomainException("User is required.");

        ClassroomId = classroomId;
        UserId = userId;
        Role = string.IsNullOrWhiteSpace(role) ? "student" : role.Trim().ToLowerInvariant();
        JoinedAt = DateTime.UtcNow;
    }

    public Guid ClassroomId { get; private set; }
    public Guid UserId { get; private set; }
    public string Role { get; private set; } = "student";
    public DateTime JoinedAt { get; private set; }
}
