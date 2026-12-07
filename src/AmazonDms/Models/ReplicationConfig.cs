using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record ReplicationConfig
{
    /// <summary>
    /// The identifier for the ReplicationConfig associated with the replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationConfigIdentifier")]
    public string? ReplicationConfigIdentifier { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of this DMS Serverless replication configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationConfigArn")]
    public string? ReplicationConfigArn { get; init; }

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

    /// <summary>
    /// The type of the replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationType")]
    public ReplicationTypeReplicationConfig? ReplicationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeConfig")]
    public ComputeConfig? ComputeConfig { get; init; }

    /// <summary>
    /// Configuration parameters for an DMS serverless replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationSettings")]
    public string? ReplicationSettings { get; init; }

    /// <summary>
    /// Additional parameters for an DMS serverless replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupplementalSettings")]
    public string? SupplementalSettings { get; init; }

    /// <summary>
    /// Table mappings specified in the replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableMappings")]
    public string? TableMappings { get; init; }

    /// <summary>
    /// The time the serverless replication config was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationConfigCreateTime")]
    public DateTimeOffset? ReplicationConfigCreateTime { get; init; }

    /// <summary>
    /// The time the serverless replication config was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationConfigUpdateTime")]
    public DateTimeOffset? ReplicationConfigUpdateTime { get; init; }

    /// <summary>
    /// Indicates whether the replication configuration is read-only. When set to true, this replication configuration is managed by DMS as part of a zero-ETL integration and cannot be modified or deleted directly. You can only modify or delete read-only replication configurations through their associated zero-ETL integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsReadOnly")]
    public bool? IsReadOnly { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
