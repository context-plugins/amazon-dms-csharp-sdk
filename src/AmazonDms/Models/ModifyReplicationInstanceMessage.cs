using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ModifyReplicationInstanceMessage
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replication instance.
    /// </summary>
    [JsonPropertyName("ReplicationInstanceArn")]
    public required string ReplicationInstanceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The amount of storage (in gigabytes) to be allocated for the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocatedStorage")]
    public int? AllocatedStorage { get; init; }

    /// <summary>
    /// Indicates whether the changes should be applied immediately or during the next maintenance window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplyImmediately")]
    public bool? ApplyImmediately { get; init; }

    /// <summary>
    /// The compute and memory capacity of the replication instance as defined for the specified replication instance class. For example to specify the instance class dms.c4.large, set this parameter to "dms.c4.large". For more information on the settings and capacities for the available replication instance classes, see Selecting the right DMS replication instance for your migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceClass")]
    public string? ReplicationInstanceClass { get; init; }

    /// <summary>
    /// Specifies the VPC security group to be used with the replication instance. The VPC security group must work with the VPC containing the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroupIds")]
    public IReadOnlyList<string>? VpcSecurityGroupIds { get; init; }

    /// <summary>
    /// The weekly time range (in UTC) during which system maintenance can occur, which might result in an outage. Changing this parameter does not result in an outage, except in the following situation, and the change is asynchronously applied as soon as possible. If moving this window to the current time, there must be at least 30 minutes between the current time and end of the window to ensure pending changes are applied. Default: Uses existing setting Format: ddd:hh24:mi-ddd:hh24:mi Valid Days: Mon | Tue | Wed | Thu | Fri | Sat | Sun Constraints: Must be at least 30 minutes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    /// <summary>
    /// Specifies whether the replication instance is a Multi-AZ deployment. You can't set the AvailabilityZone parameter if the Multi-AZ parameter is set to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAZ")]
    public bool? MultiAz { get; init; }

    /// <summary>
    /// The engine version number of the replication instance. When modifying a major engine version of an instance, also set AllowMajorVersionUpgrade to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// Indicates that major version upgrades are allowed. Changing this parameter does not result in an outage, and the change is asynchronously applied as soon as possible. This parameter must be set to true when specifying a value for the EngineVersion parameter that is a different major version than the replication instance's current version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowMajorVersionUpgrade")]
    public bool? AllowMajorVersionUpgrade { get; init; }

    /// <summary>
    /// A value that indicates that minor version upgrades are applied automatically to the replication instance during the maintenance window. Changing this parameter doesn't result in an outage, except in the case described following. The change is asynchronously applied as soon as possible. An outage does result if these factors apply: This parameter is set to true during the maintenance window. A newer minor version is available. DMS has enabled automatic patching for the given engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoMinorVersionUpgrade")]
    public bool? AutoMinorVersionUpgrade { get; init; }

    /// <summary>
    /// The replication instance identifier. This parameter is stored as a lowercase string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceIdentifier")]
    public string? ReplicationInstanceIdentifier { get; init; }

    /// <summary>
    /// The type of IP address protocol used by a replication instance, such as IPv4 only or Dual-stack that supports both IPv4 and IPv6 addressing. IPv6 only is not yet supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public string? NetworkType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KerberosAuthenticationSettings")]
    public KerberosAuthenticationSettings? KerberosAuthenticationSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyReplicationInstanceMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationInstanceArn.ValueEquals(other.ReplicationInstanceArn)
            && AllocatedStorage.ValueEquals(other.AllocatedStorage)
            && ApplyImmediately.ValueEquals(other.ApplyImmediately)
            && ReplicationInstanceClass.ValueEquals(other.ReplicationInstanceClass)
            && VpcSecurityGroupIds.ValueEquals(other.VpcSecurityGroupIds)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && MultiAz.ValueEquals(other.MultiAz)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && AllowMajorVersionUpgrade.ValueEquals(other.AllowMajorVersionUpgrade)
            && AutoMinorVersionUpgrade.ValueEquals(other.AutoMinorVersionUpgrade)
            && ReplicationInstanceIdentifier.ValueEquals(other.ReplicationInstanceIdentifier)
            && NetworkType.ValueEquals(other.NetworkType)
            && KerberosAuthenticationSettings.ValueEquals(other.KerberosAuthenticationSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationInstanceArn);
        hash.AddValue(AllocatedStorage);
        hash.AddValue(ApplyImmediately);
        hash.AddValue(ReplicationInstanceClass);
        hash.AddValue(VpcSecurityGroupIds);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(MultiAz);
        hash.AddValue(EngineVersion);
        hash.AddValue(AllowMajorVersionUpgrade);
        hash.AddValue(AutoMinorVersionUpgrade);
        hash.AddValue(ReplicationInstanceIdentifier);
        hash.AddValue(NetworkType);
        hash.AddValue(KerberosAuthenticationSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
