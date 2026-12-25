namespace JwtAuth.Api.Entities;

public class RefreshToken
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    // SHA-256 hash (hex) of the raw token. The raw token only ever lives in the browser cookie.
    public string TokenHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }

    // Null = still usable (if not expired). Set on rotation, logout or replay detection.
    public DateTime? RevokedAtUtc { get; set; }

    // Debugging aid: why it was revoked ("Rotated", "Logout", "ReplayDetected").
    public string? RevokedReason { get; set; }

    // Hash of the token that replaced this one during rotation. Lets you walk the chain A -> B -> C.
    public string? ReplacedByTokenHash { get; set; }

    // Identifies one login session. Every token produced by rotating from the same login shares it.
    public Guid FamilyId { get; set; }

    public bool IsExpired(DateTime utcNow) => utcNow >= ExpiresAtUtc;
    public bool IsRevoked => RevokedAtUtc is not null;
    public bool IsActive(DateTime utcNow) => !IsRevoked && !IsExpired(utcNow);
}
