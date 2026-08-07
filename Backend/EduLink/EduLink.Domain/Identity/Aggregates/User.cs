using EduLink.Domain.Common;
using EduLink.Domain.Identity.Events;
using Microsoft.AspNetCore.Identity;

namespace EduLink.Domain.Identity.Aggregates;

public class User : IdentityUser<Guid>
{
    private readonly List<RefreshToken> _refreshTokens = new();

    private User()
    {
        // EF Core
    }

    public User(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name is required.");

        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email is required.");

        FullName = fullName;
        Email = email;
        UserName = email;
        IsActive = true;
        IsVerified = false;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public string FullName { get; private set; } = default!;
    public string? Bio { get; private set; }
    public string? AvatarUrl { get; private set; }
    public bool IsVerified { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    public void UpdateProfile(string fullName, string? bio, string? avatarUrl)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name is required.");

        FullName = fullName;
        Bio = bio;
        AvatarUrl = avatarUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RecordLogin()
    {
        if (!IsActive)
            throw new DomainException("Inactive users cannot log in.");

        if (IsDeleted)
            throw new DomainException("Deleted users cannot log in.");

        LastLoginAt = DateTime.UtcNow;
    }

    public void Verify()
    {
        if (IsVerified)
            throw new DomainException("User is already verified.");

        IsVerified = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("User is already inactive.");

        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("User is already active.");

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Delete()
    {
        if (IsDeleted)
            throw new DomainException("User is already deleted.");

        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;

        RevokeAllTokens();
    }

    public void OnPasswordChanged()
    {
        UpdatedAt = DateTime.UtcNow;
        RevokeAllTokens();
    }

    public RefreshToken AddRefreshToken(string token, DateTime expiresAt)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new DomainException("Token is required.");

        if (expiresAt <= DateTime.UtcNow)
            throw new DomainException("Token expiry must be in the future.");

        if (!IsActive || IsDeleted)
            throw new DomainException("Cannot issue token for an inactive or deleted user.");

        var refreshToken = new RefreshToken(Id, token, expiresAt);
        _refreshTokens.Add(refreshToken);
        return refreshToken;
    }

    public void RevokeToken(string token, bool revokeDescendants = true)
    {
        var existing = _refreshTokens.FirstOrDefault(t => t.Token == token)
            ?? throw new DomainException("Token not found.");

        existing.Revoke();

        if (revokeDescendants)
            RevokeAllTokens();
    }

    public void RevokeAllTokens()
    {
        foreach (var token in _refreshTokens.Where(t => t.IsActive))
            token.Revoke();
    }
}