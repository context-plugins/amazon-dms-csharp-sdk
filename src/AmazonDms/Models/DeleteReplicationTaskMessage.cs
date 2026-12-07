using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DeleteReplicationTaskMessage
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replication task to be deleted.
    /// </summary>
    [JsonPropertyName("ReplicationTaskArn")]
    public required string ReplicationTaskArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
