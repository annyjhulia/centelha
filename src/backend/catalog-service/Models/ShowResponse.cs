namespace CatalogService.Models;

public record ShowResponse(
    Guid Id,
    int SourceItemId,
    string Title,
    string? Description,
    bool AventuraProduction,
    DateTime StartDate,
    DateTime? EndDate,
    string? PurchaseLink,
    IEnumerable<string> Genres,
    IEnumerable<VenueResponse> Venues,
    double? RatingAverage,
    int RatingCount,
    DateTime CreatedAt
);

public record VenueResponse(Guid Id, string Name, string Address, bool AventuraVenue = false);

public record SessionResponse(
    Guid Id,
    Guid VenueId,
    string VenueName,
    DateTime SessionDate,
    string? Notes
);

public record ShowDetailResponse(
    Guid Id,
    int SourceItemId,
    string Title,
    string? Description,
    bool AventuraProduction,
    DateTime StartDate,
    DateTime? EndDate,
    string? PurchaseLink,
    IEnumerable<string> Genres,
    IEnumerable<VenueResponse> Venues,
    IEnumerable<SessionResponse> Sessions,
    double? RatingAverage,
    int RatingCount,
    DateTime CreatedAt
);
