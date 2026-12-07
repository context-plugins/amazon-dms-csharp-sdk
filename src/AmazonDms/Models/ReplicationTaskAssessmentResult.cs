using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ReplicationTaskAssessmentResult
{
    /// <summary>
    /// The replication task identifier of the task on which the task assessment was run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationTaskIdentifier")]
    public string? ReplicationTaskIdentifier { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the replication task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationTaskArn")]
    public string? ReplicationTaskArn { get; init; }

    /// <summary>
    /// The date the task assessment was completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationTaskLastAssessmentDate")]
    public DateTimeOffset? ReplicationTaskLastAssessmentDate { get; init; }

    /// <summary>
    /// The status of the task assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssessmentStatus")]
    public string? AssessmentStatus { get; init; }

    /// <summary>
    /// The file containing the results of the task assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssessmentResultsFile")]
    public string? AssessmentResultsFile { get; init; }

    /// <summary>
    /// The task assessment results in JSON format. The response object only contains this field if you provide DescribeReplicationTaskAssessmentResultsMessage$ReplicationTaskArn in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssessmentResults")]
    public string? AssessmentResults { get; init; }

    /// <summary>
    /// The URL of the S3 object containing the task assessment results. The response object only contains this field if you provide DescribeReplicationTaskAssessmentResultsMessage$ReplicationTaskArn in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3ObjectUrl")]
    public string? S3ObjectUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
