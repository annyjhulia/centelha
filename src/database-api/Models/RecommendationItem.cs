using MongoDB.Bson.Serialization.Attributes;

namespace DatabaseApi.Models;

/// <summary>
/// Item within a user top-N recommendations. Sub-document of the
/// "recommendations" collection (does not live on its own).
/// </summary>
public class RecommendationItem
{
    [BsonElement("itemId")]
    public required string ItemId { get; set; }

    [BsonElement("score")]
    public double Score { get; set; }

    [BsonElement("rank")]
    public int Rank { get; set; }
}
