using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ReplicationInstance
{
    /// <summary>
    /// The replication instance identifier is a required parameter. This parameter is stored as a lowercase string. Constraints: Must contain 1-63 alphanumeric characters or hyphens. First character must be a letter. Cannot end with a hyphen or contain two consecutive hyphens. Example: myrepinstance
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceIdentifier")]
    public string? ReplicationInstanceIdentifier { get; init; }

    /// <summary>
    /// The compute and memory capacity of the replication instance as defined for the specified replication instance class. It is a required parameter, although a default value is pre-selected in the DMS console. For more information on the settings and capacities for the available replication instance classes, see Selecting the right DMS replication instance for your migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceClass")]
    public string? ReplicationInstanceClass { get; init; }

    /// <summary>
    /// The status of the replication instance. The possible return values include: "available" "creating" "deleted" "deleting" "failed" "modifying" "upgrading" "rebooting" "resetting-master-credentials" "storage-full" "incompatible-credentials" "incompatible-network" "maintenance"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceStatus")]
    public string? ReplicationInstanceStatus { get; init; }

    /// <summary>
    /// The amount of storage (in gigabytes) that is allocated for the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocatedStorage")]
    public int? AllocatedStorage { get; init; }

    /// <summary>
    /// The time the replication instance was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCreateTime")]
    public DateTimeOffset? InstanceCreateTime { get; init; }

    /// <summary>
    /// The VPC security group for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroups")]
    public IReadOnlyList<VpcSecurityGroupMembership>? VpcSecurityGroups { get; init; }

    /// <summary>
    /// The Availability Zone for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationSubnetGroup")]
    public ReplicationSubnetGroup? ReplicationSubnetGroup { get; init; }

    /// <summary>
    /// The maintenance window times for the replication instance. Any pending upgrades to the replication instance are performed during this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingModifiedValues")]
    public ReplicationPendingModifiedValues? PendingModifiedValues { get; init; }

    /// <summary>
    /// Specifies whether the replication instance is a Multi-AZ deployment. You can't set the AvailabilityZone parameter if the Multi-AZ parameter is set to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAZ")]
    public bool? MultiAz { get; init; }

    /// <summary>
    /// The engine version number of the replication instance. If an engine version number is not specified when a replication instance is created, the default is the latest engine version available. When modifying a major engine version of an instance, also set AllowMajorVersionUpgrade to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// Boolean value indicating if minor version upgrades will be automatically applied to the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoMinorVersionUpgrade")]
    public bool? AutoMinorVersionUpgrade { get; init; }

    /// <summary>
    /// An KMS key identifier that is used to encrypt the data on the replication instance. If you don't specify a value for the KmsKeyId parameter, then DMS uses your default encryption key. KMS creates the default encryption key for your Amazon Web Services account. Your Amazon Web Services account has a different default encryption key for each Amazon Web Services Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceArn")]
    public string? ReplicationInstanceArn { get; init; }

    /// <summary>
    /// The public IP address of the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstancePublicIpAddress")]
    public string? ReplicationInstancePublicIpAddress { get; init; }

    /// <summary>
    /// The private IP address of the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstancePrivateIpAddress")]
    public string? ReplicationInstancePrivateIpAddress { get; init; }

    /// <summary>
    /// One or more public IP addresses for the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstancePublicIpAddresses")]
    public IReadOnlyList<string>? ReplicationInstancePublicIpAddresses { get; init; }

    /// <summary>
    /// One or more private IP addresses for the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstancePrivateIpAddresses")]
    public IReadOnlyList<string>? ReplicationInstancePrivateIpAddresses { get; init; }

    /// <summary>
    /// One or more IPv6 addresses for the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceIpv6Addresses")]
    public IReadOnlyList<string>? ReplicationInstanceIpv6Addresses { get; init; }

    /// <summary>
    /// Specifies the accessibility options for the replication instance. A value of true represents an instance with a public IP address. A value of false represents an instance with a private IP address. The default value is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PubliclyAccessible")]
    public bool? PubliclyAccessible { get; init; }

    /// <summary>
    /// The Availability Zone of the standby replication instance in a Multi-AZ deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryAvailabilityZone")]
    public string? SecondaryAvailabilityZone { get; init; }

    /// <summary>
    /// The expiration date of the free replication instance that is part of the Free DMS program.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FreeUntil")]
    public DateTimeOffset? FreeUntil { get; init; }

    /// <summary>
    /// The DNS name servers supported for the replication instance to access your on-premise source or target database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsNameServers")]
    public string? DnsNameServers { get; init; }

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

    public virtual bool Equals(ReplicationInstance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationInstanceIdentifier.ValueEquals(other.ReplicationInstanceIdentifier)
            && ReplicationInstanceClass.ValueEquals(other.ReplicationInstanceClass)
            && ReplicationInstanceStatus.ValueEquals(other.ReplicationInstanceStatus)
            && AllocatedStorage.ValueEquals(other.AllocatedStorage)
            && InstanceCreateTime.ValueEquals(other.InstanceCreateTime)
            && VpcSecurityGroups.ValueEquals(other.VpcSecurityGroups)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && ReplicationSubnetGroup.ValueEquals(other.ReplicationSubnetGroup)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && PendingModifiedValues.ValueEquals(other.PendingModifiedValues)
            && MultiAz.ValueEquals(other.MultiAz)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && AutoMinorVersionUpgrade.ValueEquals(other.AutoMinorVersionUpgrade)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && ReplicationInstanceArn.ValueEquals(other.ReplicationInstanceArn)
            && ReplicationInstancePublicIpAddress.ValueEquals(other.ReplicationInstancePublicIpAddress)
            && ReplicationInstancePrivateIpAddress.ValueEquals(other.ReplicationInstancePrivateIpAddress)
            && ReplicationInstancePublicIpAddresses.ValueEquals(other.ReplicationInstancePublicIpAddresses)
            && ReplicationInstancePrivateIpAddresses.ValueEquals(other.ReplicationInstancePrivateIpAddresses)
            && ReplicationInstanceIpv6Addresses.ValueEquals(other.ReplicationInstanceIpv6Addresses)
            && PubliclyAccessible.ValueEquals(other.PubliclyAccessible)
            && SecondaryAvailabilityZone.ValueEquals(other.SecondaryAvailabilityZone)
            && FreeUntil.ValueEquals(other.FreeUntil)
            && DnsNameServers.ValueEquals(other.DnsNameServers)
            && NetworkType.ValueEquals(other.NetworkType)
            && KerberosAuthenticationSettings.ValueEquals(other.KerberosAuthenticationSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationInstanceIdentifier);
        hash.AddValue(ReplicationInstanceClass);
        hash.AddValue(ReplicationInstanceStatus);
        hash.AddValue(AllocatedStorage);
        hash.AddValue(InstanceCreateTime);
        hash.AddValue(VpcSecurityGroups);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(ReplicationSubnetGroup);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(PendingModifiedValues);
        hash.AddValue(MultiAz);
        hash.AddValue(EngineVersion);
        hash.AddValue(AutoMinorVersionUpgrade);
        hash.AddValue(KmsKeyId);
        hash.AddValue(ReplicationInstanceArn);
        hash.AddValue(ReplicationInstancePublicIpAddress);
        hash.AddValue(ReplicationInstancePrivateIpAddress);
        hash.AddValue(ReplicationInstancePublicIpAddresses);
        hash.AddValue(ReplicationInstancePrivateIpAddresses);
        hash.AddValue(ReplicationInstanceIpv6Addresses);
        hash.AddValue(PubliclyAccessible);
        hash.AddValue(SecondaryAvailabilityZone);
        hash.AddValue(FreeUntil);
        hash.AddValue(DnsNameServers);
        hash.AddValue(NetworkType);
        hash.AddValue(KerberosAuthenticationSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
