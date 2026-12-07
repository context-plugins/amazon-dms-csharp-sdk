using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record EndpointSetting
{
    /// <summary>
    /// The name that you want to give the endpoint settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The type of endpoint. Valid values are source and target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeEnum? Type { get; init; }

    /// <summary>
    /// Enumerated values to use for this endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnumValues")]
    public IReadOnlyList<string>? EnumValues { get; init; }

    /// <summary>
    /// A value that marks this endpoint setting as sensitive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sensitive")]
    public bool? Sensitive { get; init; }

    /// <summary>
    /// The unit of measure for this endpoint setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Units")]
    public string? Units { get; init; }

    /// <summary>
    /// The relevance or validity of an endpoint setting for an engine name and its endpoint type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Applicability")]
    public string? Applicability { get; init; }

    /// <summary>
    /// The minimum value of an endpoint setting that is of type int.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntValueMin")]
    public int? IntValueMin { get; init; }

    /// <summary>
    /// The maximum value of an endpoint setting that is of type int.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntValueMax")]
    public int? IntValueMax { get; init; }

    /// <summary>
    /// The default value of the endpoint setting if no value is specified using CreateEndpoint or ModifyEndpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultValue")]
    public string? DefaultValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EndpointSetting? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && EnumValues.ValueEquals(other.EnumValues)
            && Sensitive.ValueEquals(other.Sensitive)
            && Units.ValueEquals(other.Units)
            && Applicability.ValueEquals(other.Applicability)
            && IntValueMin.ValueEquals(other.IntValueMin)
            && IntValueMax.ValueEquals(other.IntValueMax)
            && DefaultValue.ValueEquals(other.DefaultValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(EnumValues);
        hash.AddValue(Sensitive);
        hash.AddValue(Units);
        hash.AddValue(Applicability);
        hash.AddValue(IntValueMin);
        hash.AddValue(IntValueMax);
        hash.AddValue(DefaultValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
