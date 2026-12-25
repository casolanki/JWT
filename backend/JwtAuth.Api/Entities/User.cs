namespace JwtAuth.Api.Entities;

public class User
{
    public Guid Id { get; set; }

    // Stored trimmed and lower-cased so "Bob@Mail.com" and "bob@mail.com" are the same account.
    public string Email { get; set; } = string.Empty;

    // Never the plain password: a salted, iterated hash produced by the password hasher (Milestone 2).
    public string PasswordHash { get; set; } = string.Empty;

    // Drives authorization (403 vs 200) in Milestone 3. See Roles.
    public string Role { get; set; } = Roles.User;

    public DateTime CreatedAtUtc { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}

public static class Roles
{
    public const string User = "User";
    public const string Admin = "Admin";
}
