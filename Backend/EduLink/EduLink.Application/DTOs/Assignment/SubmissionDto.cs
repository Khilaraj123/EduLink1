using EduLink.Application.DTOs.Common;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.DTOs.Assignment
{
    public sealed record SubmissionDto
    {
        public Guid Id { get; init; }
        public Guid AssignmentId { get; init; }
        public Guid StudentId { get; init; }
        public SubmissionType ContentType { get; init; }
        public string Content { get; init; } = string.Empty;
        public string? TextContent { get; init; }
        public decimal? Score { get; init; }
        public string? Feedback { get; init; }
        public bool IsLate { get; init; }
        public DateTime SubmittedAt { get; init; }
        public DateTime? GradedAt { get; init; }
        public IReadOnlyCollection<FileUploadDto> Attachments { get; init; } = [];
    }
}