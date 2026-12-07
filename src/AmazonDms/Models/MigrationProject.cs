using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record MigrationProject
{
    /// <summary>
    /// The name of the migration project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MigrationProjectName")]
    public string? MigrationProjectName { get; init; }

    /// <summary>
    /// The ARN string that uniquely identifies the migration project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MigrationProjectArn")]
    public string? MigrationProjectArn { get; init; }

    /// <summary>
    /// The time when the migration project was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MigrationProjectCreationTime")]
    public DateTimeOffset? MigrationProjectCreationTime { get; init; }

    /// <summary>
    /// Information about the source data provider, including the name or ARN, and Secrets Manager parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDataProviderDescriptors")]
    public IReadOnlyList<DataProviderDescriptor>? SourceDataProviderDescriptors { get; init; }

    /// <summary>
    /// Information about the target data provider, including the name or ARN, and Secrets Manager parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetDataProviderDescriptors")]
    public IReadOnlyList<DataProviderDescriptor>? TargetDataProviderDescriptors { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the instance profile for your migration project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceProfileArn")]
    public string? InstanceProfileArn { get; init; }

    /// <summary>
    /// The name of the associated instance profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceProfileName")]
    public string? InstanceProfileName { get; init; }

    /// <summary>
    /// The transformation rules for the migration project in JSON format. Transformation rules let you customize how DMS Schema Conversion converts your source database objects, including renaming, adding prefixes or suffixes, and changing data types. For the transformation rule format and examples, see Transformation rules in DMS Schema Conversion. Homogeneous data migrations do not support transformation rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransformationRules")]
    public string? TransformationRules { get; init; }

    /// <summary>
    /// A user-friendly description of the migration project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SchemaConversionApplicationAttributes")]
    public ScApplicationAttributes? SchemaConversionApplicationAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MigrationProject? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MigrationProjectName.ValueEquals(other.MigrationProjectName)
            && MigrationProjectArn.ValueEquals(other.MigrationProjectArn)
            && MigrationProjectCreationTime.ValueEquals(other.MigrationProjectCreationTime)
            && SourceDataProviderDescriptors.ValueEquals(other.SourceDataProviderDescriptors)
            && TargetDataProviderDescriptors.ValueEquals(other.TargetDataProviderDescriptors)
            && InstanceProfileArn.ValueEquals(other.InstanceProfileArn)
            && InstanceProfileName.ValueEquals(other.InstanceProfileName)
            && TransformationRules.ValueEquals(other.TransformationRules)
            && Description.ValueEquals(other.Description)
            && SchemaConversionApplicationAttributes.ValueEquals(other.SchemaConversionApplicationAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MigrationProjectName);
        hash.AddValue(MigrationProjectArn);
        hash.AddValue(MigrationProjectCreationTime);
        hash.AddValue(SourceDataProviderDescriptors);
        hash.AddValue(TargetDataProviderDescriptors);
        hash.AddValue(InstanceProfileArn);
        hash.AddValue(InstanceProfileName);
        hash.AddValue(TransformationRules);
        hash.AddValue(Description);
        hash.AddValue(SchemaConversionApplicationAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
