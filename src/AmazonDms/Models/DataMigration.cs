using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record DataMigration
{
    /// <summary>
    /// The user-friendly name for the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationName")]
    public string? DataMigrationName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies this replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationArn")]
    public string? DataMigrationArn { get; init; }

    /// <summary>
    /// The UTC time when DMS created the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationCreateTime")]
    public DateTimeOffset? DataMigrationCreateTime { get; init; }

    /// <summary>
    /// The UTC time when DMS started the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationStartTime")]
    public DateTimeOffset? DataMigrationStartTime { get; init; }

    /// <summary>
    /// The UTC time when data migration ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationEndTime")]
    public DateTimeOffset? DataMigrationEndTime { get; init; }

    /// <summary>
    /// The IAM role that the data migration uses to access Amazon Web Services resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceAccessRoleArn")]
    public string? ServiceAccessRoleArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the data migration's associated migration project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MigrationProjectArn")]
    public string? MigrationProjectArn { get; init; }

    /// <summary>
    /// Specifies whether the data migration is full-load only, change data capture (CDC) only, or full-load and CDC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationType")]
    public DataMigrationTypeDataMigration? DataMigrationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationSettings")]
    public DataMigrationSettings? DataMigrationSettings { get; init; }

    /// <summary>
    /// Specifies information about the data migration's source data provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDataSettings")]
    public IReadOnlyList<SourceDataSetting>? SourceDataSettings { get; init; }

    /// <summary>
    /// Specifies information about the data migration's target data provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetDataSettings")]
    public IReadOnlyList<TargetDataSetting>? TargetDataSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationStatistics")]
    public DataMigrationStatistics? DataMigrationStatistics { get; init; }

    /// <summary>
    /// The current status of the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationStatus")]
    public string? DataMigrationStatus { get; init; }

    /// <summary>
    /// The IP addresses of the endpoints for the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIpAddresses")]
    public IReadOnlyList<string>? PublicIpAddresses { get; init; }

    /// <summary>
    /// The CIDR blocks of the endpoints for the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationCidrBlocks")]
    public IReadOnlyList<string>? DataMigrationCidrBlocks { get; init; }

    /// <summary>
    /// Information about the data migration's most recent error or failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastFailureMessage")]
    public string? LastFailureMessage { get; init; }

    /// <summary>
    /// The reason the data migration last stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StopReason")]
    public string? StopReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataMigration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataMigrationName.ValueEquals(other.DataMigrationName)
            && DataMigrationArn.ValueEquals(other.DataMigrationArn)
            && DataMigrationCreateTime.ValueEquals(other.DataMigrationCreateTime)
            && DataMigrationStartTime.ValueEquals(other.DataMigrationStartTime)
            && DataMigrationEndTime.ValueEquals(other.DataMigrationEndTime)
            && ServiceAccessRoleArn.ValueEquals(other.ServiceAccessRoleArn)
            && MigrationProjectArn.ValueEquals(other.MigrationProjectArn)
            && DataMigrationType.ValueEquals(other.DataMigrationType)
            && DataMigrationSettings.ValueEquals(other.DataMigrationSettings)
            && SourceDataSettings.ValueEquals(other.SourceDataSettings)
            && TargetDataSettings.ValueEquals(other.TargetDataSettings)
            && DataMigrationStatistics.ValueEquals(other.DataMigrationStatistics)
            && DataMigrationStatus.ValueEquals(other.DataMigrationStatus)
            && PublicIpAddresses.ValueEquals(other.PublicIpAddresses)
            && DataMigrationCidrBlocks.ValueEquals(other.DataMigrationCidrBlocks)
            && LastFailureMessage.ValueEquals(other.LastFailureMessage)
            && StopReason.ValueEquals(other.StopReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataMigrationName);
        hash.AddValue(DataMigrationArn);
        hash.AddValue(DataMigrationCreateTime);
        hash.AddValue(DataMigrationStartTime);
        hash.AddValue(DataMigrationEndTime);
        hash.AddValue(ServiceAccessRoleArn);
        hash.AddValue(MigrationProjectArn);
        hash.AddValue(DataMigrationType);
        hash.AddValue(DataMigrationSettings);
        hash.AddValue(SourceDataSettings);
        hash.AddValue(TargetDataSettings);
        hash.AddValue(DataMigrationStatistics);
        hash.AddValue(DataMigrationStatus);
        hash.AddValue(PublicIpAddresses);
        hash.AddValue(DataMigrationCidrBlocks);
        hash.AddValue(LastFailureMessage);
        hash.AddValue(StopReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
