using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record CreateReplicationConfigMessage
{
    /// <summary>
    /// A unique identifier that you want to use to create a ReplicationConfigArn that is returned as part of the output from this action. You can then pass this output ReplicationConfigArn as the value of the ReplicationConfigArn option for other actions to identify both DMS Serverless replications and replication configurations that you want those actions to operate on. For some actions, you can also use either this unique identifier or a corresponding ARN in action filters to identify the specific replication and replication configuration to operate on.
    /// </summary>
    [JsonPropertyName("ReplicationConfigIdentifier")]
    public required string ReplicationConfigIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the source endpoint for this DMS Serverless replication configuration.
    /// </summary>
    [JsonPropertyName("SourceEndpointArn")]
    public required string SourceEndpointArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the target endpoint for this DMS serverless replication configuration.
    /// </summary>
    [JsonPropertyName("TargetEndpointArn")]
    public required string TargetEndpointArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ComputeConfig")]
    public required ComputeConfig ComputeConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of DMS Serverless replication to provision using this replication configuration. Possible values: "full-load" "cdc" "full-load-and-cdc"
    /// </summary>
    [JsonPropertyName("ReplicationType")]
    public required ReplicationTypeAwsDatabaseMigrationServiceReplicationConfigApi ReplicationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// JSON table mappings for DMS Serverless replications that are provisioned using this replication configuration. For more information, see Specifying table selection and transformations rules using JSON.
    /// </summary>
    [JsonPropertyName("TableMappings")]
    public required string TableMappings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional JSON settings for DMS Serverless replications that are provisioned using this replication configuration. For example, see Change processing tuning settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationSettings")]
    public string? ReplicationSettings { get; init; }

    /// <summary>
    /// Optional JSON settings for specifying supplemental data. For more information, see Specifying supplemental data for task settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupplementalSettings")]
    public string? SupplementalSettings { get; init; }

    /// <summary>
    /// Optional unique value or name that you set for a given resource that can be used to construct an Amazon Resource Name (ARN) for that resource. For more information, see Fine-grained access control using resource names and tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIdentifier")]
    public string? ResourceIdentifier { get; init; }

    /// <summary>
    /// One or more optional tags associated with resources used by the DMS Serverless replication. For more information, see Tagging resources in Database Migration Service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateReplicationConfigMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationConfigIdentifier.ValueEquals(other.ReplicationConfigIdentifier)
            && SourceEndpointArn.ValueEquals(other.SourceEndpointArn)
            && TargetEndpointArn.ValueEquals(other.TargetEndpointArn)
            && ComputeConfig.ValueEquals(other.ComputeConfig)
            && ReplicationType.ValueEquals(other.ReplicationType)
            && TableMappings.ValueEquals(other.TableMappings)
            && ReplicationSettings.ValueEquals(other.ReplicationSettings)
            && SupplementalSettings.ValueEquals(other.SupplementalSettings)
            && ResourceIdentifier.ValueEquals(other.ResourceIdentifier)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationConfigIdentifier);
        hash.AddValue(SourceEndpointArn);
        hash.AddValue(TargetEndpointArn);
        hash.AddValue(ComputeConfig);
        hash.AddValue(ReplicationType);
        hash.AddValue(TableMappings);
        hash.AddValue(ReplicationSettings);
        hash.AddValue(SupplementalSettings);
        hash.AddValue(ResourceIdentifier);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
