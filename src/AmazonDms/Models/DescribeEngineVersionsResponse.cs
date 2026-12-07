using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DescribeEngineVersionsResponse
{
    /// <summary>
    /// Returned EngineVersion objects that describe the replication instance engine versions used in the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersions")]
    public IReadOnlyList<EngineVersion>? EngineVersions { get; init; }

    /// <summary>
    /// An optional pagination token provided by a previous request. If this parameter is specified, the response includes only records beyond the marker, up to the value specified by MaxRecords.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeEngineVersionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EngineVersions.ValueEquals(other.EngineVersions)
            && Marker.ValueEquals(other.Marker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EngineVersions);
        hash.AddValue(Marker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
