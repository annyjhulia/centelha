namespace TrackingService.Models;

/// <summary>
/// Taxonomy of the behavioral events accepted by the Tracking Service
/// (see docs/ArquiteturaRecomendacao.md §1). The values are case-sensitive and
/// identical to what is stored in the "type" field of the interactions collection.
/// </summary>
public static class InteractionType
{
    public const string View = "view";
    public const string Click = "click";
    public const string Dwell = "dwell";
    public const string Favorite = "favorite";
    public const string BuyLink = "buyLink";
    public const string Search = "search";

    public static readonly IReadOnlySet<string> All =
        new HashSet<string>(StringComparer.Ordinal) { View, Click, Dwell, Favorite, BuyLink, Search };
}
