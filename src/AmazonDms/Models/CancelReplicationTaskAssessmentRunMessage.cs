using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record CancelReplicationTaskAssessmentRunMessage
{
    /// <summary>
    /// Amazon Resource Name (ARN) of the premigration assessment run to be canceled.
    /// </summary>
    [JsonPropertyName("ReplicationTaskAssessmentRunArn")]
    public required string ReplicationTaskAssessmentRunArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
