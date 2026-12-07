using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ReplicationTaskAssessmentRunProgress
{
    /// <summary>
    /// The number of individual assessments that are specified to run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndividualAssessmentCount")]
    public int? IndividualAssessmentCount { get; init; }

    /// <summary>
    /// The number of individual assessments that have completed, successfully or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndividualAssessmentCompletedCount")]
    public int? IndividualAssessmentCompletedCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
