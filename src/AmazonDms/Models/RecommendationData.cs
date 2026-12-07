using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record RecommendationData
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RdsEngine")]
    public RdsRecommendation? RdsEngine { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
