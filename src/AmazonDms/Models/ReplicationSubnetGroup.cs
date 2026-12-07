using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ReplicationSubnetGroup
{
    /// <summary>
    /// The identifier of the replication instance subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationSubnetGroupIdentifier")]
    public string? ReplicationSubnetGroupIdentifier { get; init; }

    /// <summary>
    /// A description for the replication subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationSubnetGroupDescription")]
    public string? ReplicationSubnetGroupDescription { get; init; }

    /// <summary>
    /// The ID of the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The status of the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetGroupStatus")]
    public string? SubnetGroupStatus { get; init; }

    /// <summary>
    /// The subnets that are in the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subnets")]
    public IReadOnlyList<Subnet>? Subnets { get; init; }

    /// <summary>
    /// The IP addressing protocol supported by the subnet group. This is used by a replication instance with values such as IPv4 only or Dual-stack that supports both IPv4 and IPv6 addressing. IPv6 only is not yet supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedNetworkTypes")]
    public IReadOnlyList<string>? SupportedNetworkTypes { get; init; }

    /// <summary>
    /// Indicates whether the replication subnet group is read-only. When set to true, this subnet group is managed by DMS as part of a zero-ETL integration and cannot be modified or deleted directly. You can only modify or delete read-only subnet groups through their associated zero-ETL integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsReadOnly")]
    public bool? IsReadOnly { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicationSubnetGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationSubnetGroupIdentifier.ValueEquals(other.ReplicationSubnetGroupIdentifier)
            && ReplicationSubnetGroupDescription.ValueEquals(other.ReplicationSubnetGroupDescription)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetGroupStatus.ValueEquals(other.SubnetGroupStatus)
            && Subnets.ValueEquals(other.Subnets)
            && SupportedNetworkTypes.ValueEquals(other.SupportedNetworkTypes)
            && IsReadOnly.ValueEquals(other.IsReadOnly)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationSubnetGroupIdentifier);
        hash.AddValue(ReplicationSubnetGroupDescription);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetGroupStatus);
        hash.AddValue(Subnets);
        hash.AddValue(SupportedNetworkTypes);
        hash.AddValue(IsReadOnly);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
