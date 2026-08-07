using EduLink.Application.DTOs.Common;

namespace EduLink.Application.DTOs.Classroom
{
    public sealed record ResourceDto
    {
        public Guid Id { get; init; }
        public Guid ClassroomId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public bool IsPinned { get; init; }
        public DateTime UploadedAt { get; init; }
        public IReadOnlyCollection<FileUploadDto> Files { get; init; } = [];
    }
}
