using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record EngineVersion
{
    /// <summary>
    /// The version number of the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Version")]
    public string? Version { get; init; }

    /// <summary>
    /// The lifecycle status of the replication instance version. Valid values are DEPRECATED, DEFAULT_VERSION, and ACTIVE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Lifecycle")]
    public string? Lifecycle { get; init; }

    /// <summary>
    /// The release status of the replication instance version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReleaseStatus")]
    public ReleaseStatusAwsDatabaseMigrationServiceOperationsApi? ReleaseStatus { get; init; }

    /// <summary>
    /// The date when the replication instance version became publicly available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchDate")]
    public DateTimeOffset? LaunchDate { get; init; }

    /// <summary>
    /// The date when the replication instance will be automatically upgraded. This setting only applies if the auto-minor-version setting is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoUpgradeDate")]
    public DateTimeOffset? AutoUpgradeDate { get; init; }

    /// <summary>
    /// The date when the replication instance version will be deprecated and can no longer be requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeprecationDate")]
    public DateTimeOffset? DeprecationDate { get; init; }

    /// <summary>
    /// The date when the replication instance will have a version upgrade forced.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForceUpgradeDate")]
    public DateTimeOffset? ForceUpgradeDate { get; init; }

    /// <summary>
    /// The list of valid replication instance versions that you can upgrade to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableUpgrades")]
    public IReadOnlyList<string>? AvailableUpgrades { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EngineVersion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Version.ValueEquals(other.Version)
            && Lifecycle.ValueEquals(other.Lifecycle)
            && ReleaseStatus.ValueEquals(other.ReleaseStatus)
            && LaunchDate.ValueEquals(other.LaunchDate)
            && AutoUpgradeDate.ValueEquals(other.AutoUpgradeDate)
            && DeprecationDate.ValueEquals(other.DeprecationDate)
            && ForceUpgradeDate.ValueEquals(other.ForceUpgradeDate)
            && AvailableUpgrades.ValueEquals(other.AvailableUpgrades)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Version);
        hash.AddValue(Lifecycle);
        hash.AddValue(ReleaseStatus);
        hash.AddValue(LaunchDate);
        hash.AddValue(AutoUpgradeDate);
        hash.AddValue(DeprecationDate);
        hash.AddValue(ForceUpgradeDate);
        hash.AddValue(AvailableUpgrades);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
