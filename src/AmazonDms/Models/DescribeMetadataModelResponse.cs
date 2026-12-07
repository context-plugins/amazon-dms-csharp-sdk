using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DescribeMetadataModelResponse
{
    /// <summary>
    /// The name of the metadata model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetadataModelName")]
    public string? MetadataModelName { get; init; }

    /// <summary>
    /// The type of the metadata model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetadataModelType")]
    public string? MetadataModelType { get; init; }

    /// <summary>
    /// A list of counterpart metadata models in the target. This field is populated only when Origin is SOURCE and after the object has been converted by DMS Schema Conversion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetMetadataModels")]
    public IReadOnlyList<MetadataModelReference>? TargetMetadataModels { get; init; }

    /// <summary>
    /// The SQL text of the metadata model. This field might not be populated for some metadata models.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Definition")]
    public string? Definition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeMetadataModelResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetadataModelName.ValueEquals(other.MetadataModelName)
            && MetadataModelType.ValueEquals(other.MetadataModelType)
            && TargetMetadataModels.ValueEquals(other.TargetMetadataModels)
            && Definition.ValueEquals(other.Definition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetadataModelName);
        hash.AddValue(MetadataModelType);
        hash.AddValue(TargetMetadataModels);
        hash.AddValue(Definition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
