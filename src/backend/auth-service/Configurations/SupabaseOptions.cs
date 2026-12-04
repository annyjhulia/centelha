namespace AuthService.Configurations;

public sealed class SupabaseOptions
{
    public string Url { get; init; } = string.Empty;
    public string AnonKey { get; init; } = string.Empty;

    public string NormalizedUrl => Url.TrimEnd('/');
}