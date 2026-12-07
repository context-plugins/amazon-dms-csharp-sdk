using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ReplicationTaskAssessmentRunResultStatistic
{
    /// <summary>
    /// The number of individual assessments that successfully passed all checks in the assessment run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Passed")]
    public int? Passed { get; init; }

    /// <summary>
    /// The number of individual assessments that failed to meet the criteria defined in the assessment run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Failed")]
    public int? Failed { get; init; }

    /// <summary>
    /// The number of individual assessments that encountered a critical error and could not complete properly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Error")]
    public int? Error { get; init; }

    /// <summary>
    /// Indicates that the recent completed AssessmentRun triggered a warning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Warning")]
    public int? Warning { get; init; }

    /// <summary>
    /// The number of individual assessments that were cancelled during the assessment run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cancelled")]
    public int? Cancelled { get; init; }

    /// <summary>
    /// The number of individual assessments that were skipped during the assessment run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Skipped")]
    public int? Skipped { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
