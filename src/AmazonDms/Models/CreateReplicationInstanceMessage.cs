using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record CreateReplicationInstanceMessage
{
    /// <summary>
    /// The replication instance identifier. This parameter is stored as a lowercase string. Constraints: Must contain 1-63 alphanumeric characters or hyphens. First character must be a letter. Can't end with a hyphen or contain two consecutive hyphens. Example: myrepinstance
    /// </summary>
    [JsonPropertyName("ReplicationInstanceIdentifier")]
    public required string ReplicationInstanceIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The amount of storage (in gigabytes) to be initially allocated for the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocatedStorage")]
    public int? AllocatedStorage { get; init; }

    /// <summary>
    /// The compute and memory capacity of the replication instance as defined for the specified replication instance class. For example to specify the instance class dms.c4.large, set this parameter to "dms.c4.large". For more information on the settings and capacities for the available replication instance classes, see Choosing the right DMS replication instance; and, Selecting the best size for a replication instance.
    /// </summary>
    [JsonPropertyName("ReplicationInstanceClass")]
    public required string ReplicationInstanceClass
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the VPC security group to be used with the replication instance. The VPC security group must work with the VPC containing the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroupIds")]
    public IReadOnlyList<string>? VpcSecurityGroupIds { get; init; }

    /// <summary>
    /// The Availability Zone where the replication instance will be created. The default value is a random, system-chosen Availability Zone in the endpoint's Amazon Web Services Region, for example: us-east-1d.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// A subnet group to associate with the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationSubnetGroupIdentifier")]
    public string? ReplicationSubnetGroupIdentifier { get; init; }

    /// <summary>
    /// The weekly time range during which system maintenance can occur, in Universal Coordinated Time (UTC). Format: ddd:hh24:mi-ddd:hh24:mi Default: A 30-minute window selected at random from an 8-hour block of time per Amazon Web Services Region, occurring on a random day of the week. Valid Days: Mon, Tue, Wed, Thu, Fri, Sat, Sun Constraints: Minimum 30-minute window.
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
    /// The engine version number of the replication instance. If an engine version number is not specified when a replication instance is created, the default is the latest engine version available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// A value that indicates whether minor engine upgrades are applied automatically to the replication instance during the maintenance window. This parameter defaults to true. Default: true
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoMinorVersionUpgrade")]
    public bool? AutoMinorVersionUpgrade { get; init; }

    /// <summary>
    /// One or more tags to be assigned to the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// An KMS key identifier that is used to encrypt the data on the replication instance. If you don't specify a value for the KmsKeyId parameter, then DMS uses your default encryption key. KMS creates the default encryption key for your Amazon Web Services account. Your Amazon Web Services account has a different default encryption key for each Amazon Web Services Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// Specifies the accessibility options for the replication instance. A value of true represents an instance with a public IP address. A value of false represents an instance with a private IP address. The default value is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PubliclyAccessible")]
    public bool? PubliclyAccessible { get; init; }

    /// <summary>
    /// A list of custom DNS name servers supported for the replication instance to access your on-premise source or target database. This list overrides the default name servers supported by the replication instance. You can specify a comma-separated list of internet addresses for up to four on-premise DNS name servers. For example: "1.1.1.1,2.2.2.2,3.3.3.3,4.4.4.4"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsNameServers")]
    public string? DnsNameServers { get; init; }

    /// <summary>
    /// A friendly name for the resource identifier at the end of the EndpointArn response parameter that is returned in the created Endpoint object. The value for this parameter can have up to 31 characters. It can contain only ASCII letters, digits, and hyphen ('-'). Also, it can't end with a hyphen or contain two consecutive hyphens, and can only begin with a letter, such as Example-App-ARN1. For example, this value might result in the EndpointArn value arn:aws:dms:eu-west-1:012345678901:rep:Example-App-ARN1. If you don't specify a ResourceIdentifier value, DMS generates a default identifier value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIdentifier")]
    public string? ResourceIdentifier { get; init; }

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

    public virtual bool Equals(CreateReplicationInstanceMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationInstanceIdentifier.ValueEquals(other.ReplicationInstanceIdentifier)
            && AllocatedStorage.ValueEquals(other.AllocatedStorage)
            && ReplicationInstanceClass.ValueEquals(other.ReplicationInstanceClass)
            && VpcSecurityGroupIds.ValueEquals(other.VpcSecurityGroupIds)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && ReplicationSubnetGroupIdentifier.ValueEquals(other.ReplicationSubnetGroupIdentifier)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && MultiAz.ValueEquals(other.MultiAz)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && AutoMinorVersionUpgrade.ValueEquals(other.AutoMinorVersionUpgrade)
            && Tags.ValueEquals(other.Tags)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && PubliclyAccessible.ValueEquals(other.PubliclyAccessible)
            && DnsNameServers.ValueEquals(other.DnsNameServers)
            && ResourceIdentifier.ValueEquals(other.ResourceIdentifier)
            && NetworkType.ValueEquals(other.NetworkType)
            && KerberosAuthenticationSettings.ValueEquals(other.KerberosAuthenticationSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationInstanceIdentifier);
        hash.AddValue(AllocatedStorage);
        hash.AddValue(ReplicationInstanceClass);
        hash.AddValue(VpcSecurityGroupIds);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(ReplicationSubnetGroupIdentifier);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(MultiAz);
        hash.AddValue(EngineVersion);
        hash.AddValue(AutoMinorVersionUpgrade);
        hash.AddValue(Tags);
        hash.AddValue(KmsKeyId);
        hash.AddValue(PubliclyAccessible);
        hash.AddValue(DnsNameServers);
        hash.AddValue(ResourceIdentifier);
        hash.AddValue(NetworkType);
        hash.AddValue(KerberosAuthenticationSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
