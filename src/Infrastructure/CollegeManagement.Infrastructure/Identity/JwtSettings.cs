namespace CollegeManagement.Infrastructure.Identity;

/// <summary>
/// JWT signing/validation settings, bound from the "Jwt" configuration section.
/// Shared by the token generator (Infrastructure) and the bearer auth handler (API).
/// </summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "CollegeManagement";
    public string Audience { get; set; } = "CollegeManagement.Client";
    public int ExpiryMinutes { get; set; } = 120;
}
