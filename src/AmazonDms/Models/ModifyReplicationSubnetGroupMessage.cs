using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ModifyReplicationSubnetGroupMessage
{
    /// <summary>
    /// The name of the replication instance subnet group.
    /// </summary>
    [JsonPropertyName("ReplicationSubnetGroupIdentifier")]
    public required string ReplicationSubnetGroupIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the replication instance subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationSubnetGroupDescription")]
    public string? ReplicationSubnetGroupDescription { get; init; }

    /// <summary>
    /// A list of subnet IDs.
    /// </summary>
    [JsonPropertyName("SubnetIds")]
    public required IReadOnlyList<string> SubnetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyReplicationSubnetGroupMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationSubnetGroupIdentifier.ValueEquals(other.ReplicationSubnetGroupIdentifier)
            && ReplicationSubnetGroupDescription.ValueEquals(other.ReplicationSubnetGroupDescription)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationSubnetGroupIdentifier);
        hash.AddValue(ReplicationSubnetGroupDescription);
        hash.AddValue(SubnetIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
