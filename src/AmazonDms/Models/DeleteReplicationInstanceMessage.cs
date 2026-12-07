using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DeleteReplicationInstanceMessage
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replication instance to be deleted.
    /// </summary>
    [JsonPropertyName("ReplicationInstanceArn")]
    public required string ReplicationInstanceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
