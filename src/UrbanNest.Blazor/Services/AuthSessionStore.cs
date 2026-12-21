using UrbanNest.Blazor.Models;

namespace UrbanNest.Blazor.Services;

// Current Blazor circuit ke andar active JWT session memory mein rakhta hai
public class AuthSessionStore
{
    public string? Token { get; private set; }

    public DateTime? ExpiresAt { get; private set; }

    public UserDto? User { get; private set; }

    public bool IsAuthenticated =>
        !string.IsNullOrWhiteSpace(Token) &&
        User is not null &&
        ExpiresAt.HasValue &&
        ExpiresAt.Value > DateTime.UtcNow;

    public void SetSession(LoginResponseDto login)
    {
        Token = login.Token;
        ExpiresAt = login.ExpiresAt;
        User = login.User;
    }

    public void Clear()
    {
        Token = null;
        ExpiresAt = null;
        User = null;
    }
}
