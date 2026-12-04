using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using TrackingService.Configurations;

namespace TrackingService.Services;

/// <summary>
/// Pseudonymizes the user identifier (JWT "sub" claim) before persisting,
/// fulfilling LGPD/RNF06. Uses HMAC-SHA256 with an application secret, in a
/// DETERMINISTIC way: the same user always generates the same pseudo-identifier — essential
/// for the KNN to group the interactions of the same user. Without the secret, the
/// pseudo-id → real user mapping is not reversible.
/// </summary>
public sealed class Pseudonymizer : IPseudonymizer
{
    private readonly byte[] _key;

    public Pseudonymizer(IOptions<TrackingOptions> options)
    {
        var secret = options.Value.PseudonymizationSecret;
        if (string.IsNullOrWhiteSpace(secret))
            throw new InvalidOperationException("Tracking:PseudonymizationSecret not configured.");

        _key = Encoding.UTF8.GetBytes(secret);
    }

    public string Pseudonymize(string subject)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);

        using var hmac = new HMACSHA256(_key);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(subject));

        // 8 bytes => 16 hex chars. A 2^64 space makes the collision probability
        // among ~20k users negligible, keeping the id short and readable.
        var hex = Convert.ToHexString(hash.AsSpan(0, 8)).ToLowerInvariant();
        return $"u_{hex}";
    }
}
