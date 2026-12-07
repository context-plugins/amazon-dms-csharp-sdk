using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record CreateReplicationSubnetGroupMessage
{
    /// <summary>
    /// The name for the replication subnet group. This value is stored as a lowercase string. Constraints: Must contain no more than 255 alphanumeric characters, periods, underscores, or hyphens. Must not be "default". Example: mySubnetgroup
    /// </summary>
    [JsonPropertyName("ReplicationSubnetGroupIdentifier")]
    public required string ReplicationSubnetGroupIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description for the subnet group. Constraints: This parameter Must not contain non-printable control characters.
    /// </summary>
    [JsonPropertyName("ReplicationSubnetGroupDescription")]
    public required string ReplicationSubnetGroupDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Two or more subnet IDs to be assigned to the subnet group.
    /// </summary>
    [JsonPropertyName("SubnetIds")]
    public required IReadOnlyList<string> SubnetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One or more tags to be assigned to the subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateReplicationSubnetGroupMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationSubnetGroupIdentifier.ValueEquals(other.ReplicationSubnetGroupIdentifier)
            && ReplicationSubnetGroupDescription.ValueEquals(other.ReplicationSubnetGroupDescription)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationSubnetGroupIdentifier);
        hash.AddValue(ReplicationSubnetGroupDescription);
        hash.AddValue(SubnetIds);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
