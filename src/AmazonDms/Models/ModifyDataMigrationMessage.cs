using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record ModifyDataMigrationMessage
{
    /// <summary>
    /// The identifier (name or ARN) of the data migration to modify.
    /// </summary>
    [JsonPropertyName("DataMigrationIdentifier")]
    public required string DataMigrationIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new name for the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationName")]
    public string? DataMigrationName { get; init; }

    /// <summary>
    /// Whether to enable Cloudwatch logs for the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableCloudwatchLogs")]
    public bool? EnableCloudwatchLogs { get; init; }

    /// <summary>
    /// The new service access role ARN for the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceAccessRoleArn")]
    public string? ServiceAccessRoleArn { get; init; }

    /// <summary>
    /// The new migration type for the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataMigrationType")]
    public DataMigrationTypeModifyDataMigrationMessage? DataMigrationType { get; init; }

    /// <summary>
    /// The new information about the source data provider for the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDataSettings")]
    public IReadOnlyList<SourceDataSetting>? SourceDataSettings { get; init; }

    /// <summary>
    /// The new information about the target data provider for the data migration.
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
    /// A JSON-formatted string that defines what objects to include and exclude from the migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelectionRules")]
    public string? SelectionRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyDataMigrationMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataMigrationIdentifier.ValueEquals(other.DataMigrationIdentifier)
            && DataMigrationName.ValueEquals(other.DataMigrationName)
            && EnableCloudwatchLogs.ValueEquals(other.EnableCloudwatchLogs)
            && ServiceAccessRoleArn.ValueEquals(other.ServiceAccessRoleArn)
            && DataMigrationType.ValueEquals(other.DataMigrationType)
            && SourceDataSettings.ValueEquals(other.SourceDataSettings)
            && TargetDataSettings.ValueEquals(other.TargetDataSettings)
            && NumberOfJobs.ValueEquals(other.NumberOfJobs)
            && SelectionRules.ValueEquals(other.SelectionRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataMigrationIdentifier);
        hash.AddValue(DataMigrationName);
        hash.AddValue(EnableCloudwatchLogs);
        hash.AddValue(ServiceAccessRoleArn);
        hash.AddValue(DataMigrationType);
        hash.AddValue(SourceDataSettings);
        hash.AddValue(TargetDataSettings);
        hash.AddValue(NumberOfJobs);
        hash.AddValue(SelectionRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
