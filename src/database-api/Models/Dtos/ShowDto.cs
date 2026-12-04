namespace DatabaseApi.Models.Dtos;

public record ShowDto(
    Guid Id,
    int SourceItemId,
    string Title,
    string? Description,
    bool AventuraProduction,
    DateTime StartDate,
    DateTime? EndDate,
    string? PurchaseLink,
    IEnumerable<string> Genres,
    IEnumerable<VenueDto> Venues,
    double? RatingAverage,
    int RatingCount,
    DateTime CreatedAt
);

public record VenueDto(Guid Id, string Name, string Address, bool AventuraVenue = false);

public record SessionDto(
    Guid Id,
    Guid VenueId,
    string VenueName,
    DateTime SessionDate,
    string? Notes
);

public record ShowDetailDto(
    Guid Id,
    int SourceItemId,
    string Title,
    string? Description,
    bool AventuraProduction,
    DateTime StartDate,
    DateTime? EndDate,
    string? PurchaseLink,
    IEnumerable<string> Genres,
    IEnumerable<VenueDto> Venues,
    IEnumerable<SessionDto> Sessions,
    double? RatingAverage,
    int RatingCount,
    DateTime CreatedAt
);
