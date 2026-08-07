namespace EduLink.Application.DTOs.Common
{
    public sealed record FileUploadDto
    {
        public Guid Id { get; init; }
        public string FileName { get; init; } = string.Empty;
        public string Url { get; init; } = string.Empty;
        public string ContentType { get; init; } = string.Empty;
        public long SizeInBytes { get; init; }
        public DateTime UploadedAt { get; init; }
    }
}
