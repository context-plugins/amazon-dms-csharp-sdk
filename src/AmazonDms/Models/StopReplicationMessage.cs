using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record StopReplicationMessage
{
    /// <summary>
    /// The Amazon Resource Name of the replication to stop.
    /// </summary>
    [JsonPropertyName("ReplicationConfigArn")]
    public required string ReplicationConfigArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
