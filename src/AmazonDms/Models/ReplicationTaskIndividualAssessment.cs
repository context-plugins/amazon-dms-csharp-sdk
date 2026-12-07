using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ReplicationTaskIndividualAssessment
{
    /// <summary>
    /// Amazon Resource Name (ARN) of this individual assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationTaskIndividualAssessmentArn")]
    public string? ReplicationTaskIndividualAssessmentArn { get; init; }

    /// <summary>
    /// ARN of the premigration assessment run that is created to run this individual assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationTaskAssessmentRunArn")]
    public string? ReplicationTaskAssessmentRunArn { get; init; }

    /// <summary>
    /// Name of this individual assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndividualAssessmentName")]
    public string? IndividualAssessmentName { get; init; }

    /// <summary>
    /// Individual assessment status. This status can have one of the following values: "cancelled" "error" "failed" "passed" "pending" "skipped" "running"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// Date when this individual assessment was started as part of running the StartReplicationTaskAssessmentRun operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationTaskIndividualAssessmentStartDate")]
    public DateTimeOffset? ReplicationTaskIndividualAssessmentStartDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
