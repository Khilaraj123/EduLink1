using EduLink.Application.DTOs.Common;

namespace EduLink.Application.DTOs.Classroom
{
    public sealed record AnnouncementDto
    {
        public Guid Id { get; init; }
        public Guid ClassroomId { get; init; }
        public Guid AuthorId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Content { get; init; } = string.Empty;
        public bool IsScheduled { get; init; }
        public DateTime? ScheduledAt { get; init; }
        public DateTime CreatedAt { get; init; }
        public IReadOnlyCollection<FileUploadDto> Attachments { get; init; } = [];
    }
}
