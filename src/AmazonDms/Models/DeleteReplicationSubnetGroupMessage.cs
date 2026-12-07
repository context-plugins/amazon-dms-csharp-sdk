using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DeleteReplicationSubnetGroupMessage
{
    /// <summary>
    /// The subnet group name of the replication instance.
    /// </summary>
    [JsonPropertyName("ReplicationSubnetGroupIdentifier")]
    public required string ReplicationSubnetGroupIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
