using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record RunFleetAdvisorLsaAnalysisResponse
{
    /// <summary>
    /// The ID of the LSA analysis run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LsaAnalysisId")]
    public string? LsaAnalysisId { get; init; }

    /// <summary>
    /// The status of the LSA analysis, for example COMPLETED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
