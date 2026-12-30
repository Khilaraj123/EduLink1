using EduLink.Application.DTOs.Common;
using EduLink.Domain.Files.Aggregates;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.API.Controllers.Assignments;

internal static class AssignmentAttachmentStorage
{
    public const long MaxAttachmentBytes = 100_000_000; // 100 MB

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        // Images (SVG excluded to prevent stored XSS)
        ".png", ".jpg", ".jpeg", ".gif", ".webp",
        // Videos
        ".mp4", ".webm", ".ogg", ".mov", ".m4v",
        // Audio
        ".mp3", ".wav", ".m4a", ".aac",
        // Documents & Archives
        ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx",
        ".txt", ".md", ".csv", ".json", ".zip", ".rar", ".7z"
    };

    public static bool IsAllowedExtension(string extension) =>
        !string.IsNullOrWhiteSpace(extension) && AllowedExtensions.Contains(extension);

    public static async Task<(string Url, FileMetadata Metadata)> SaveFileAsync(
        IWebHostEnvironment environment,
        HttpRequest request,
        IFormFile file,
        string subfolder,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(file.FileName);
        if (!IsAllowedExtension(extension))
        {
            throw new InvalidOperationException(
                "Unsupported file type. Allowed: images, videos, audio, PDF, Office documents, txt, md, csv, json, zip, rar, 7z.");
        }

        if (file.Length <= 0 || file.Length > MaxAttachmentBytes)
            throw new InvalidOperationException("File size must be between 1 byte and 100 MB.");

        var webRoot = string.IsNullOrWhiteSpace(environment.WebRootPath)
            ? Path.Combine(environment.ContentRootPath, "wwwroot")
            : environment.WebRootPath;

        var targetDir = Path.Combine(webRoot, "uploads", subfolder, ownerId.ToString("N"));
        Directory.CreateDirectory(targetDir);

        var safeFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(targetDir, safeFileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        var url = $"{request.Scheme}://{request.Host}/uploads/{subfolder}/{ownerId:N}/{safeFileName}";
        var contentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? "application/octet-stream"
            : file.ContentType;

        var metadata = new FileMetadata(
            Path.GetFileName(file.FileName),
            contentType,
            file.Length);

        return (url, metadata);
    }

    public static FileUploadDto ToDto(FileAttachment attachment) => new()
    {
        Id = attachment.Id,
        FileName = attachment.Metadata.FileName,
        Url = attachment.FileUrl,
        ContentType = attachment.Metadata.ContentType,
        SizeInBytes = attachment.Metadata.FileSize,
        UploadedAt = attachment.CreatedAt
    };
}
