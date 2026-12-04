namespace TrackingService.Configurations;

/// <summary>Tracking Service specific configuration.</summary>
public sealed class TrackingOptions
{
    /// <summary>
    /// Secret (HMAC key) used to pseudonymize the user identifier before
    /// persistence (LGPD / RNF06). Must come from an environment variable / .env and
    /// must NEVER be committed. The same key must be stable across runs, otherwise
    /// the same user would generate different pseudo-ids and break the KNN grouping.
    /// </summary>
    public string PseudonymizationSecret { get; init; } = string.Empty;
}
