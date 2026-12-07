using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ModifyMigrationProjectMessage
{
    /// <summary>
    /// The identifier of the migration project. Identifiers must begin with a letter and must contain only ASCII letters, digits, and hyphens. They can't end with a hyphen, or contain two consecutive hyphens.
    /// </summary>
    [JsonPropertyName("MigrationProjectIdentifier")]
    public required string MigrationProjectIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A user-friendly name for the migration project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MigrationProjectName")]
    public string? MigrationProjectName { get; init; }

    /// <summary>
    /// Information about the source data provider, including the name, ARN, and Amazon Web Services Secrets Manager parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDataProviderDescriptors")]
    public IReadOnlyList<DataProviderDescriptorDefinition>? SourceDataProviderDescriptors { get; init; }

    /// <summary>
    /// Information about the target data provider, including the name, ARN, and Amazon Web Services Secrets Manager parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetDataProviderDescriptors")]
    public IReadOnlyList<DataProviderDescriptorDefinition>? TargetDataProviderDescriptors { get; init; }

    /// <summary>
    /// The name or Amazon Resource Name (ARN) for the instance profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceProfileIdentifier")]
    public string? InstanceProfileIdentifier { get; init; }

    /// <summary>
    /// A JSON string that specifies the transformation rules for the migration project. Transformation rules let you customize how DMS Schema Conversion converts your source database objects, including renaming, adding prefixes or suffixes, and changing data types. For the transformation rule format and examples, see Transformation rules in DMS Schema Conversion. Homogeneous data migrations do not support transformation rules.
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

    public virtual bool Equals(ModifyMigrationProjectMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MigrationProjectIdentifier.ValueEquals(other.MigrationProjectIdentifier)
            && MigrationProjectName.ValueEquals(other.MigrationProjectName)
            && SourceDataProviderDescriptors.ValueEquals(other.SourceDataProviderDescriptors)
            && TargetDataProviderDescriptors.ValueEquals(other.TargetDataProviderDescriptors)
            && InstanceProfileIdentifier.ValueEquals(other.InstanceProfileIdentifier)
            && TransformationRules.ValueEquals(other.TransformationRules)
            && Description.ValueEquals(other.Description)
            && SchemaConversionApplicationAttributes.ValueEquals(other.SchemaConversionApplicationAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MigrationProjectIdentifier);
        hash.AddValue(MigrationProjectName);
        hash.AddValue(SourceDataProviderDescriptors);
        hash.AddValue(TargetDataProviderDescriptors);
        hash.AddValue(InstanceProfileIdentifier);
        hash.AddValue(TransformationRules);
        hash.AddValue(Description);
        hash.AddValue(SchemaConversionApplicationAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
