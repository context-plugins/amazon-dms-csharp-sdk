using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record OrderableReplicationInstance
{
    /// <summary>
    /// The version of the replication engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The compute and memory capacity of the replication instance as defined for the specified replication instance class. For example to specify the instance class dms.c4.large, set this parameter to "dms.c4.large". For more information on the settings and capacities for the available replication instance classes, see Selecting the right DMS replication instance for your migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceClass")]
    public string? ReplicationInstanceClass { get; init; }

    /// <summary>
    /// The type of storage used by the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageType")]
    public string? StorageType { get; init; }

    /// <summary>
    /// The minimum amount of storage (in gigabytes) that can be allocated for the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinAllocatedStorage")]
    public int? MinAllocatedStorage { get; init; }

    /// <summary>
    /// The minimum amount of storage (in gigabytes) that can be allocated for the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxAllocatedStorage")]
    public int? MaxAllocatedStorage { get; init; }

    /// <summary>
    /// The default amount of storage (in gigabytes) that is allocated for the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultAllocatedStorage")]
    public int? DefaultAllocatedStorage { get; init; }

    /// <summary>
    /// The amount of storage (in gigabytes) that is allocated for the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludedAllocatedStorage")]
    public int? IncludedAllocatedStorage { get; init; }

    /// <summary>
    /// List of Availability Zones for this replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// The value returned when the specified EngineVersion of the replication instance is in Beta or test mode. This indicates some features might not work as expected. DMS supports the ReleaseStatus parameter in versions 3.1.4 and later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReleaseStatus")]
    public ReleaseStatus? ReleaseStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrderableReplicationInstance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EngineVersion.ValueEquals(other.EngineVersion)
            && ReplicationInstanceClass.ValueEquals(other.ReplicationInstanceClass)
            && StorageType.ValueEquals(other.StorageType)
            && MinAllocatedStorage.ValueEquals(other.MinAllocatedStorage)
            && MaxAllocatedStorage.ValueEquals(other.MaxAllocatedStorage)
            && DefaultAllocatedStorage.ValueEquals(other.DefaultAllocatedStorage)
            && IncludedAllocatedStorage.ValueEquals(other.IncludedAllocatedStorage)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && ReleaseStatus.ValueEquals(other.ReleaseStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EngineVersion);
        hash.AddValue(ReplicationInstanceClass);
        hash.AddValue(StorageType);
        hash.AddValue(MinAllocatedStorage);
        hash.AddValue(MaxAllocatedStorage);
        hash.AddValue(DefaultAllocatedStorage);
        hash.AddValue(IncludedAllocatedStorage);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(ReleaseStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
