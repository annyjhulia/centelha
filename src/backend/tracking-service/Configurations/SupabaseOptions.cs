namespace TrackingService.Configurations;

/// <summary>
/// Configuration of the JWT issuer (Supabase) used to validate the received token
/// and extract the user. Mirrors the configuration already used in the API Gateway and Auth Service.
/// </summary>
public sealed class SupabaseOptions
{
    public string Url { get; init; } = string.Empty;
    public string JwtAudience { get; init; } = "authenticated";

    public string NormalizedUrl => Url.TrimEnd('/');
    public string JwtIssuer => $"{NormalizedUrl}/auth/v1";
}
