namespace CatalogService.Models;

public sealed record ShowSummary(
    Guid Id,
    string Title,
    string Genre,
    double Rating,
    string PriceFrom
);

public sealed record ShowDetail(
    Guid Id,
    string Title,
    string Genre,
    string? Description,
    double Rating,
    int RatingCount,
    DateTime StartDate,
    DateTime? EndDate,
    string? Venue,
    string PriceFrom
);

public sealed record ShowsListResponse(
    IEnumerable<ShowSummary> Shows,
    int Total
);
