using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record ModifyReplicationConfigMessage
{
    /// <summary>
    /// The Amazon Resource Name of the replication to modify.
    /// </summary>
    [JsonPropertyName("ReplicationConfigArn")]
    public required string ReplicationConfigArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new replication config to apply to the replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationConfigIdentifier")]
    public string? ReplicationConfigIdentifier { get; init; }

    /// <summary>
    /// The type of replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationType")]
    public ReplicationTypeModifyReplicationConfigMessage? ReplicationType { get; init; }

    /// <summary>
    /// Table mappings specified in the replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableMappings")]
    public string? TableMappings { get; init; }

    /// <summary>
    /// The settings for the replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationSettings")]
    public string? ReplicationSettings { get; init; }

    /// <summary>
    /// Additional settings for the replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupplementalSettings")]
    public string? SupplementalSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeConfig")]
    public ComputeConfig? ComputeConfig { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the source endpoint for this DMS serverless replication configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceEndpointArn")]
    public string? SourceEndpointArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the target endpoint for this DMS serverless replication configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetEndpointArn")]
    public string? TargetEndpointArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
