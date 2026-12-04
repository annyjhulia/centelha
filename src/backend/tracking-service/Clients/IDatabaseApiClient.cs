using TrackingService.Models;

namespace TrackingService.Clients;

public interface IDatabaseApiClient
{
    Task PostInteractionAsync(InteractionDocument interaction, CancellationToken cancellationToken);
}
