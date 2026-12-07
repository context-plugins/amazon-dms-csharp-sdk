using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record MoveReplicationTaskMessage
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the task that you want to move.
    /// </summary>
    [JsonPropertyName("ReplicationTaskArn")]
    public required string ReplicationTaskArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the replication instance where you want to move the task to.
    /// </summary>
    [JsonPropertyName("TargetReplicationInstanceArn")]
    public required string TargetReplicationInstanceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
