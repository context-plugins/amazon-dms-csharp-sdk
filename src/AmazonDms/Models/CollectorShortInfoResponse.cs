using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record CollectorShortInfoResponse
{
    /// <summary>
    /// The reference ID of the Fleet Advisor collector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollectorReferencedId")]
    public string? CollectorReferencedId { get; init; }

    /// <summary>
    /// The name of the Fleet Advisor collector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollectorName")]
    public string? CollectorName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
