using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DescribeReplicationTaskAssessmentRunsResponse
{
    /// <summary>
    /// A pagination token returned for you to pass to a subsequent request. If you pass this token as the Marker value in a subsequent request, the response includes only records beyond the marker, up to the value specified in the request by MaxRecords.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// One or more premigration assessment runs as specified by Filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationTaskAssessmentRuns")]
    public IReadOnlyList<ReplicationTaskAssessmentRun>? ReplicationTaskAssessmentRuns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeReplicationTaskAssessmentRunsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Marker.ValueEquals(other.Marker)
            && ReplicationTaskAssessmentRuns.ValueEquals(other.ReplicationTaskAssessmentRuns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Marker);
        hash.AddValue(ReplicationTaskAssessmentRuns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
