using EduLink.Domain.Common;

namespace EduLink.Domain.Identity.Aggregates;

public class RefreshToken : AuditableEntity
{
    private RefreshToken()
    {
    }

    internal RefreshToken(Guid userId, string token, DateTime expiresAt)
    {
        if (userId == Guid.Empty)
            throw new DomainException("User is required.");

        if (string.IsNullOrWhiteSpace(token))
            throw new DomainException("Token value is required.");

        if (expiresAt <= DateTime.UtcNow)
            throw new DomainException("Token expiry must be in the future.");

        UserId = userId;
        Token = token;
        ExpiresAt = expiresAt;
        CreatedAt = DateTime.UtcNow;
    }

    public string Token { get; private set; } = default!;
    public Guid UserId { get; private set; }
    public User User { get; private set; } = default!;
    public DateTime ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsActive => !IsRevoked && !IsExpired;

    internal void Revoke()
    {
        if (IsRevoked)
            throw new DomainException("Token is already revoked.");

        IsRevoked = true;
        RevokedAt = DateTime.UtcNow;
    }
}