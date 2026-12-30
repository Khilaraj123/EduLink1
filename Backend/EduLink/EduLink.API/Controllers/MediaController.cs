using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduLink.API.Controllers;

[Route("api/media")]
[ApiController]
public class MediaController : ControllerBase
{
    private static readonly HashSet<string> AllowedVideoExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp4", ".webm", ".ogg", ".mov", ".m4v"
    };

    private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".gif", ".webp"
    };

    private const long MaxVideoBytes = 200_000_000; // 200 MB
    private const long MaxImageBytes = 10_000_000;  // 10 MB

    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<MediaController> _logger;

    public MediaController(IWebHostEnvironment environment, ILogger<MediaController> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    [HttpPost("upload")]
    [Authorize(Roles = "Instructor,Admin")]
    [RequestSizeLimit(MaxVideoBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxVideoBytes)]
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "Please select a file to upload." });

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension))
            return BadRequest(new { message = "File extension is required." });

        var isVideo = AllowedVideoExtensions.Contains(extension);
        var isImage = AllowedImageExtensions.Contains(extension);

        if (!isVideo && !isImage)
        {
            return BadRequest(new
            {
                message = "Unsupported file type. Allowed videos: mp4, webm, ogg, mov, m4v. Allowed images: png, jpg, jpeg, gif, webp."
            });
        }

        if (isVideo && file.Length > MaxVideoBytes)
            return BadRequest(new { message = "Video file exceeds the 200 MB limit." });

        if (isImage && file.Length > MaxImageBytes)
            return BadRequest(new { message = "Image file exceeds the 10 MB limit." });

        var webRoot = _environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
            webRoot = Path.Combine(_environment.ContentRootPath, "wwwroot");

        var folder = isVideo ? "videos" : "images";
        var targetDir = Path.Combine(webRoot, "uploads", folder);
        Directory.CreateDirectory(targetDir);

        var safeFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(targetDir, safeFileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        var url = $"{Request.Scheme}://{Request.Host}/uploads/{folder}/{safeFileName}";

        _logger.LogInformation(
            "Uploaded {Kind} file '{OriginalName}' ({Bytes} bytes) as {FileName}",
            isVideo ? "video" : "image",
            file.FileName,
            file.Length,
            safeFileName);

        return Ok(new
        {
            url,
            fileName = file.FileName,
            contentType = file.ContentType,
            size = file.Length,
            kind = isVideo ? "video" : "image"
        });
    }
}
