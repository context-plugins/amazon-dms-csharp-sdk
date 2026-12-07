using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ModifyInstanceProfileMessage
{
    /// <summary>
    /// The identifier of the instance profile. Identifiers must begin with a letter and must contain only ASCII letters, digits, and hyphens. They can't end with a hyphen, or contain two consecutive hyphens.
    /// </summary>
    [JsonPropertyName("InstanceProfileIdentifier")]
    public required string InstanceProfileIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Availability Zone where the instance profile runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key that is used to encrypt the connection parameters for the instance profile. If you don't specify a value for the KmsKeyArn parameter, then DMS uses an Amazon Web Services owned encryption key to encrypt your resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    /// <summary>
    /// Specifies the accessibility options for the instance profile. A value of true represents an instance profile with a public IP address. A value of false represents an instance profile with a private IP address. The default value is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PubliclyAccessible")]
    public bool? PubliclyAccessible { get; init; }

    /// <summary>
    /// Specifies the network type for the instance profile. A value of IPV4 represents an instance profile with IPv4 network type and only supports IPv4 addressing. A value of IPV6 represents an instance profile with IPv6 network type and only supports IPv6 addressing. A value of DUAL represents an instance profile with dual network type that supports IPv4 and IPv6 addressing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public string? NetworkType { get; init; }

    /// <summary>
    /// A user-friendly name for the instance profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceProfileName")]
    public string? InstanceProfileName { get; init; }

    /// <summary>
    /// A user-friendly description for the instance profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A subnet group to associate with the instance profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetGroupIdentifier")]
    public string? SubnetGroupIdentifier { get; init; }

    /// <summary>
    /// Specifies the VPC security groups to be used with the instance profile. The VPC security group must work with the VPC containing the instance profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSecurityGroups")]
    public IReadOnlyList<string>? VpcSecurityGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyInstanceProfileMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceProfileIdentifier.ValueEquals(other.InstanceProfileIdentifier)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && PubliclyAccessible.ValueEquals(other.PubliclyAccessible)
            && NetworkType.ValueEquals(other.NetworkType)
            && InstanceProfileName.ValueEquals(other.InstanceProfileName)
            && Description.ValueEquals(other.Description)
            && SubnetGroupIdentifier.ValueEquals(other.SubnetGroupIdentifier)
            && VpcSecurityGroups.ValueEquals(other.VpcSecurityGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceProfileIdentifier);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(PubliclyAccessible);
        hash.AddValue(NetworkType);
        hash.AddValue(InstanceProfileName);
        hash.AddValue(Description);
        hash.AddValue(SubnetGroupIdentifier);
        hash.AddValue(VpcSecurityGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
