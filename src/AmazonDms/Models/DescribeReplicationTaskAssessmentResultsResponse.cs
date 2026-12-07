using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DescribeReplicationTaskAssessmentResultsResponse
{
    /// <summary>
    /// An optional pagination token provided by a previous request. If this parameter is specified, the response includes only records beyond the marker, up to the value specified by MaxRecords.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description>The Amazon S3 bucket where the task assessment report is located.</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BucketName")]
    public string? BucketName { get; init; }

    /// <summary>
    /// The task assessment report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationTaskAssessmentResults")]
    public IReadOnlyList<ReplicationTaskAssessmentResult>? ReplicationTaskAssessmentResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeReplicationTaskAssessmentResultsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Marker.ValueEquals(other.Marker)
            && BucketName.ValueEquals(other.BucketName)
            && ReplicationTaskAssessmentResults.ValueEquals(other.ReplicationTaskAssessmentResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Marker);
        hash.AddValue(BucketName);
        hash.AddValue(ReplicationTaskAssessmentResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
