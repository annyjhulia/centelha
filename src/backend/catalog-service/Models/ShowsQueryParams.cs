using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Models;

public class ShowsQueryParams
{
    /// <summary>Filter by show title (partial, case-insensitive).</summary>
    [FromQuery(Name = "title")]
    public string? Title { get; set; }

    /// <summary>Filter by genre name (partial, case-insensitive).</summary>
    [FromQuery(Name = "genre")]
    public string? Genre { get; set; }

    /// <summary>Return only shows starting on or after this date (ISO 8601).</summary>
    [FromQuery(Name = "startDate")]
    public DateTime? StartDate { get; set; }

    /// <summary>Return only shows ending on or before this date (ISO 8601).</summary>
    [FromQuery(Name = "endDate")]
    public DateTime? EndDate { get; set; }

    /// <summary>Filter by Aventura Teatros productions only.</summary>
    [FromQuery(Name = "aventuraProduction")]
    public bool? AventuraProduction { get; set; }

    /// <summary>Page number (1-based). Default: 1.</summary>
    [FromQuery(Name = "page")]
    public int Page { get; set; } = 1;

    /// <summary>Items per page (max 100). Default: 10.</summary>
    [FromQuery(Name = "pageSize")]
    public int PageSize { get; set; } = 10;
}
