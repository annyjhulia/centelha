using System.ComponentModel.DataAnnotations;

namespace DatabaseApi.Models.Dtos;

public class InteractionRequest
{
    [Required]
    public string UserId { get; set; } = null!;

    /// <summary>view | click | dwell | search | favorite | buyLink</summary>
    [Required]
    public string Type { get; set; } = null!;

    public string? SessionId { get; set; }
    public string? EventId { get; set; }
    public long? DurationMs { get; set; }
    public string? SearchTerm { get; set; }
    public string? FromScreen { get; set; }
    public string? ToScreen { get; set; }
    public bool? Value { get; set; }
}
