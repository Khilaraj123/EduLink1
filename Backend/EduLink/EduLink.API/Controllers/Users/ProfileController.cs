using EduLink.Application.DTOs.User;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Identity.Aggregates;
using EduLink.Domain.Profiles.Aggregates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.API.Controllers.Users;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IApplicationDbContext _dbContext;
    private readonly IFollowService _followService;
    private readonly UserManager<User> _userManager;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ProfileController> _logger;

    private static readonly HashSet<string> AllowedAvatarExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".gif", ".webp"
    };

    private const long MaxAvatarBytes = 5_000_000; // 5 MB

    public ProfileController(
        IUserService userService,
        ICurrentUserService currentUserService,
        IApplicationDbContext dbContext,
        IFollowService followService,
        UserManager<User> userManager,
        IWebHostEnvironment environment,
        ILogger<ProfileController> logger)
    {
        _userService = userService;
        _currentUserService = currentUserService;
        _dbContext = dbContext;
        _followService = followService;
        _userManager = userManager;
        _environment = environment;
        _logger = logger;
    }

    public sealed record ProfileVisibilityRequest(bool IsPublic);

    private async Task<bool> IsAdminUserAsync(Guid userId)
    {
        var target = await _userManager.FindByIdAsync(userId.ToString());
        return target is not null && await _userManager.IsInRoleAsync(target, "Admin");
    }

    private async Task<(bool IsPublic, bool IsSelf, bool IsFollowing, bool FollowsYou, bool IsFriend, bool CanViewContent)>
        GetAccessStateAsync(Guid targetUserId, CancellationToken cancellationToken)
    {
        var isAuthenticated = User.Identity?.IsAuthenticated == true;
        var viewerId = isAuthenticated ? _currentUserService.GetUserId() : Guid.Empty;
        var isSelf = isAuthenticated && viewerId == targetUserId;

        var profile = await _dbContext.Profiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == targetUserId, cancellationToken);
        var isPublic = profile?.IsPublic ?? true;

        var isFollowing = isAuthenticated && !isSelf &&
                          await _followService.IsFollowingAsync(viewerId, targetUserId, cancellationToken);
        var followsYou = isAuthenticated && !isSelf &&
                         await _followService.IsFollowingAsync(targetUserId, viewerId, cancellationToken);
        var isFriend = isFollowing && followsYou;
        var canViewContent = isSelf || isPublic || isFriend;

        return (isPublic, isSelf, isFollowing, followsYou, isFriend, canViewContent);
    }

    [HttpGet("me/visibility")]
    public async Task<ActionResult<object>> GetMyVisibilityAsync(CancellationToken cancellationToken = default)
    {
        var userId = _currentUserService.GetUserId();
        var profile = await _dbContext.Profiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        return Ok(new { isPublic = profile?.IsPublic ?? true });
    }

    [HttpPut("me/visibility")]
    public async Task<ActionResult<object>> UpdateMyVisibilityAsync(
        [FromBody] ProfileVisibilityRequest request,
        CancellationToken cancellationToken = default)
    {
        var userId = _currentUserService.GetUserId();
        var profile = await _dbContext.Profiles
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (profile is null)
        {
            profile = new UserProfile(userId);
            profile.SetVisibility(request.IsPublic);
            await _dbContext.Profiles.AddAsync(profile, cancellationToken);
        }
        else
        {
            profile.SetVisibility(request.IsPublic);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new { isPublic = profile.IsPublic });
    }

    [HttpPost("me/avatar")]
    [RequestSizeLimit(MaxAvatarBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxAvatarBytes)]
    public async Task<ActionResult<object>> UploadAvatarAsync(
        IFormFile file,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "Please select an image file." });

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedAvatarExtensions.Contains(extension))
            return BadRequest(new { message = "Unsupported image type. Allowed: png, jpg, jpeg, gif, webp." });

        if (file.Length > MaxAvatarBytes)
            return BadRequest(new { message = "Avatar image must be 5 MB or smaller." });

        var userId = _currentUserService.GetUserId();
        var user = await _userService.GetByIdAsync(userId, cancellationToken);

        var webRoot = string.IsNullOrWhiteSpace(_environment.WebRootPath)
            ? Path.Combine(_environment.ContentRootPath, "wwwroot")
            : _environment.WebRootPath;

        var targetDir = Path.Combine(webRoot, "uploads", "avatars", userId.ToString("N"));
        Directory.CreateDirectory(targetDir);

        var safeFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(targetDir, safeFileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        var avatarUrl = $"{Request.Scheme}://{Request.Host}/uploads/avatars/{userId:N}/{safeFileName}";

        await _userService.UpdateProfileAsync(
            userId,
            new UpdateUserDto
            {
                FullName = user.FullName,
                Bio = user.Bio,
                AvatarUrl = avatarUrl
            },
            cancellationToken);

        return Ok(new { avatarUrl });
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetMyProfileAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var userId = _currentUserService.GetUserId();
            var user = await _userService.GetByIdAsync(userId, cancellationToken);

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get current user profile");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{userId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> GetProfileByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var access = await GetAccessStateAsync(userId, cancellationToken);
            if (!access.IsSelf && await IsAdminUserAsync(userId))
                return NotFound(new { message = "Profile not found." });

            var user = await _userService.GetByIdAsync(userId, cancellationToken);

            return Ok(new
            {
                id = user.Id,
                fullName = user.FullName,
                email = access.IsSelf ? user.Email : "",
                role = user.Role,
                bio = access.CanViewContent ? user.Bio : null,
                avatarUrl = user.AvatarUrl,
                isVerified = user.IsVerified,
                isPublic = access.IsPublic,
                isFollowing = access.IsFollowing,
                followsYou = access.FollowsYou,
                isFriend = access.IsFriend,
                canViewContent = access.CanViewContent,
                createdAt = user.CreatedAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get profile for user {UserId}", userId);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("me")]
    public async Task<ActionResult<UserDto>> UpdateMyProfileAsync(
        UpdateUserDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var userId = _currentUserService.GetUserId();
            var user = await _userService.UpdateProfileAsync(userId, request, cancellationToken);

            _logger.LogInformation("User {UserId} updated their profile", userId);

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update user profile");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{userId:guid}/public")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> GetPublicProfileAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var isSelf = User.Identity?.IsAuthenticated == true && _currentUserService.GetUserId() == userId;
            if (!isSelf && await IsAdminUserAsync(userId))
                return NotFound(new { message = "Profile not found." });

            var user = await _userService.GetByIdAsync(userId, cancellationToken);
            var profile = await _dbContext.Profiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
            var isPublic = profile?.IsPublic ?? true;

            return Ok(new
            {
                userId = user.Id,
                fullName = user.FullName,
                avatarUrl = user.AvatarUrl,
                isVerified = user.IsVerified,
                isPublic,
                createdAt = user.CreatedAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get public profile for user {UserId}", userId);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("search/{query}")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> SearchAsync(
        string query,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
                return BadRequest(new { message = "Search query must be at least 2 characters" });

            var results = await _userService.SearchAsync(query, page, pageSize, cancellationToken);

            return Ok(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search users");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{userId:guid}/activity")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> GetUserActivityAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var access = await GetAccessStateAsync(userId, cancellationToken);
            if (!access.IsSelf && await IsAdminUserAsync(userId))
                return NotFound(new { message = "Profile not found." });

            if (!access.CanViewContent)
                return Forbid();

            var activity = await _userService.GetUserActivityAsync(userId, cancellationToken);
            return Ok(activity);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to get user activity for {UserId}", userId);
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("{userId:guid}/content")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> GetUserContentAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var access = await GetAccessStateAsync(userId, cancellationToken);
        if (!access.IsSelf && await IsAdminUserAsync(userId))
            return NotFound(new { message = "Profile not found." });

        if (!access.CanViewContent)
        {
            return Ok(new
            {
                canViewContent = false,
                isPublic = access.IsPublic,
                isFriend = access.IsFriend,
                posts = Array.Empty<object>(),
                courses = Array.Empty<object>()
            });
        }

        var questions = await _dbContext.Questions
            .AsNoTracking()
            .Include(q => q.Answers)
            .Where(q => q.AuthorId == userId && q.Scope != "Community" && q.ScopeId == null)
            .OrderByDescending(q => q.CreatedAt)
            .Take(50)
            .ToListAsync(cancellationToken);

        var qIds = questions.Select(q => q.Id).ToList();
        var imagesByQ = qIds.Count > 0
            ? (await _dbContext.FileAttachments
                .AsNoTracking()
                .Where(f => f.QuestionId != null && qIds.Contains(f.QuestionId.Value))
                .OrderBy(f => f.CreatedAt)
                .Select(f => new { QuestionId = f.QuestionId!.Value, f.FileUrl })
                .ToListAsync(cancellationToken))
                .GroupBy(x => x.QuestionId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.FileUrl).ToList())
            : new Dictionary<Guid, List<string>>();

        var posts = questions.Select(q => new
        {
            id = q.Id,
            title = q.Title,
            body = q.Body,
            tags = q.Tags,
            upvoteCount = q.UpVoteCount,
            answerCount = q.Answers.Count,
            isAnswered = q.IsAnswered,
            images = imagesByQ.GetValueOrDefault(q.Id, new List<string>()),
            createdAt = DateTime.SpecifyKind(q.CreatedAt, DateTimeKind.Utc)
        });

        var coursesQuery = _dbContext.Courses
            .AsNoTracking()
            .Where(c => c.InstructorId == userId);

        if (!access.IsSelf)
            coursesQuery = coursesQuery.Where(c => c.Status == EduLink.Domain.SharedKernel.Enums.CourseStatus.Published);

        var courses = await coursesQuery
            .OrderByDescending(c => c.CreatedAt)
            .Take(50)
            .Select(c => new
            {
                id = c.Id,
                title = c.Title,
                description = c.Description,
                thumbnailUrl = c.ThumbnailUrl,
                price = c.Price.Amount,
                currency = c.Price.Currency,
                level = c.Level.ToString(),
                status = c.Status.ToString(),
                createdAt = DateTime.SpecifyKind(c.CreatedAt, DateTimeKind.Utc)
            })
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            canViewContent = true,
            isPublic = access.IsPublic,
            isFriend = access.IsFriend,
            posts,
            courses
        });
    }
}