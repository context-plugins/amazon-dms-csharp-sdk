using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record CreateDataMigrationMessage
{
    /// <summary>
    /// A user-friendly name for the data migration. Data migration names have the following constraints: Must begin with a letter, and can only contain ASCII letters, digits, and hyphens. Can't end with a hyphen or contain two consecutive hyphens. Length must be from 1 to 255 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationName")]
    public string? DataMigrationName { get; init; }

    /// <summary>
    /// An identifier for the migration project.
    /// </summary>
    [JsonPropertyName("MigrationProjectIdentifier")]
    public required string MigrationProjectIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies if the data migration is full-load only, change data capture (CDC) only, or full-load and CDC.
    /// </summary>
    [JsonPropertyName("DataMigrationType")]
    public required DataMigrationType DataMigrationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the service access role that you want to use to create the data migration.
    /// </summary>
    [JsonPropertyName("ServiceAccessRoleArn")]
    public required string ServiceAccessRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether to enable CloudWatch logs for the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableCloudwatchLogs")]
    public bool? EnableCloudwatchLogs { get; init; }

    /// <summary>
    /// Specifies information about the source data provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDataSettings")]
    public IReadOnlyList<SourceDataSetting>? SourceDataSettings { get; init; }

    /// <summary>
    /// Specifies information about the target data provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetDataSettings")]
    public IReadOnlyList<TargetDataSetting>? TargetDataSettings { get; init; }

    /// <summary>
    /// The number of parallel jobs that trigger parallel threads to unload the tables from the source, and then load them to the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfJobs")]
    public int? NumberOfJobs { get; init; }

    /// <summary>
    /// One or more tags to be assigned to the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// An optional JSON string specifying what tables, views, and schemas to include or exclude from the migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelectionRules")]
    public string? SelectionRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDataMigrationMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataMigrationName.ValueEquals(other.DataMigrationName)
            && MigrationProjectIdentifier.ValueEquals(other.MigrationProjectIdentifier)
            && DataMigrationType.ValueEquals(other.DataMigrationType)
            && ServiceAccessRoleArn.ValueEquals(other.ServiceAccessRoleArn)
            && EnableCloudwatchLogs.ValueEquals(other.EnableCloudwatchLogs)
            && SourceDataSettings.ValueEquals(other.SourceDataSettings)
            && TargetDataSettings.ValueEquals(other.TargetDataSettings)
            && NumberOfJobs.ValueEquals(other.NumberOfJobs)
            && Tags.ValueEquals(other.Tags)
            && SelectionRules.ValueEquals(other.SelectionRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataMigrationName);
        hash.AddValue(MigrationProjectIdentifier);
        hash.AddValue(DataMigrationType);
        hash.AddValue(ServiceAccessRoleArn);
        hash.AddValue(EnableCloudwatchLogs);
        hash.AddValue(SourceDataSettings);
        hash.AddValue(TargetDataSettings);
        hash.AddValue(NumberOfJobs);
        hash.AddValue(Tags);
        hash.AddValue(SelectionRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
