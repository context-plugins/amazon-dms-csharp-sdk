using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record FleetAdvisorLsaAnalysisResponse
{
    /// <summary>
    /// The ID of an LSA analysis run by a Fleet Advisor collector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LsaAnalysisId")]
    public string? LsaAnalysisId { get; init; }

    /// <summary>
    /// The status of an LSA analysis run by a Fleet Advisor collector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
