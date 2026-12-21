namespace UrbanNest.API.Features.Identity;

public class JwtSettings
{
    // Configuration mein is naam ke section se parhi jayengi: "Jwt:Key", "Jwt:Issuer" ...
    public const string SectionName = "Jwt";

    // Token kis ne jaari kiya
    public string Issuer { get; set; } = "UrbanNest.API";

    // Token kis ke liye hai
    public string Audience { get; set; } = "UrbanNest.Portal";

    // Secret signing key. Sirf user-secrets ya environment variable se aayegi,
    // yahan jaan boojh kar koi value nahi.
    public string Key { get; set; } = string.Empty;

    // Token kitni der valid rahe
    public int ExpiryMinutes { get; set; } = 60;
}