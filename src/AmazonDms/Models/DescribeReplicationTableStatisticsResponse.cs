using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DescribeReplicationTableStatisticsResponse
{
    /// <summary>
    /// The Amazon Resource Name of the replication config.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationConfigArn")]
    public string? ReplicationConfigArn { get; init; }

    /// <summary>
    /// An optional pagination token provided by a previous request. If this parameter is specified, the response includes only records beyond the marker, up to the value specified by MaxRecords.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// Returns table statistics on the replication, including table name, rows inserted, rows updated, and rows deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationTableStatistics")]
    public IReadOnlyList<TableStatistics>? ReplicationTableStatistics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeReplicationTableStatisticsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationConfigArn.ValueEquals(other.ReplicationConfigArn)
            && Marker.ValueEquals(other.Marker)
            && ReplicationTableStatistics.ValueEquals(other.ReplicationTableStatistics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationConfigArn);
        hash.AddValue(Marker);
        hash.AddValue(ReplicationTableStatistics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
