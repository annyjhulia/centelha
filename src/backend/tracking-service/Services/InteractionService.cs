using System.Diagnostics;
using TrackingService.Clients;
using TrackingService.Models;

namespace TrackingService.Services;

/// <summary>
/// Flow for recording a behavioral event: validate → pseudonymize the user →
/// build the document → forward to the Database API. Does not access MongoDB directly.
/// </summary>
public sealed class InteractionService : IInteractionService
{
    private readonly IPseudonymizer _pseudonymizer;
    private readonly IDatabaseApiClient _databaseApi;
    private readonly ILogger<InteractionService> _logger;

    public InteractionService(
        IPseudonymizer pseudonymizer,
        IDatabaseApiClient databaseApi,
        ILogger<InteractionService> logger)
    {
        _pseudonymizer = pseudonymizer;
        _databaseApi = databaseApi;
        _logger = logger;
    }

    public async Task<TrackingResult> RecordAsync(
        string subject, TrackingEventRequest request, CancellationToken cancellationToken)
    {
        var error = InteractionValidator.Validate(request);
        if (error is not null)
        {
            _logger.LogWarning("Validation failed: {Error}", error);
            return TrackingResult.Invalid(error);
        }

        var pseudoUserId = _pseudonymizer.Pseudonymize(subject);

        var document = new InteractionDocument
        {
            UserId = pseudoUserId,
            Type = request.Type!,
            EventId = request.EventId,
            SessionId = request.SessionId,
            DurationMs = request.DurationMs,
            SearchTerm = request.SearchTerm,
            FromScreen = request.FromScreen,
            ToScreen = request.ToScreen,
            Value = request.Value,
            CreatedAt = DateTime.UtcNow
        };

        _logger.LogInformation(
            "Encaminhando para database-api: userId={UserId} type={Type} eventId={EventId}",
            pseudoUserId, document.Type, document.EventId ?? "(none)");

        var sw = Stopwatch.StartNew();
        try
        {
            await _databaseApi.PostInteractionAsync(document, cancellationToken);
            sw.Stop();
            _logger.LogInformation(
                "Interaction persisted successfully in {ElapsedMs}ms (userId={UserId} type={Type})",
                sw.ElapsedMilliseconds, pseudoUserId, document.Type);
            return TrackingResult.Ok();
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex,
                "Failed to persist interaction after {ElapsedMs}ms (userId={UserId} type={Type})",
                sw.ElapsedMilliseconds, pseudoUserId, document.Type);
            throw;  // controller transforma em 500
        }
    }
}
