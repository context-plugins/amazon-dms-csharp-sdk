using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ReplicationPendingModifiedValues
{
    /// <summary>
    /// The compute and memory capacity of the replication instance as defined for the specified replication instance class. For more information on the settings and capacities for the available replication instance classes, see Selecting the right DMS replication instance for your migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceClass")]
    public string? ReplicationInstanceClass { get; init; }

    /// <summary>
    /// The amount of storage (in gigabytes) that is allocated for the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocatedStorage")]
    public int? AllocatedStorage { get; init; }

    /// <summary>
    /// Specifies whether the replication instance is a Multi-AZ deployment. You can't set the AvailabilityZone parameter if the Multi-AZ parameter is set to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAZ")]
    public bool? MultiAz { get; init; }

    /// <summary>
    /// The engine version number of the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The type of IP address protocol used by a replication instance, such as IPv4 only or Dual-stack that supports both IPv4 and IPv6 addressing. IPv6 only is not yet supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public string? NetworkType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
