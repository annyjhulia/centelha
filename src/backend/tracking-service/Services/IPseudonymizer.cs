namespace TrackingService.Services;

/// <summary>Transforms the real user identifier into a stable pseudo-identifier.</summary>
public interface IPseudonymizer
{
    string Pseudonymize(string subject);
}
