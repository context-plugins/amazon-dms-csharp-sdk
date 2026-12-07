using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DeleteReplicationConfigMessage
{
    /// <summary>
    /// The replication config to delete.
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
