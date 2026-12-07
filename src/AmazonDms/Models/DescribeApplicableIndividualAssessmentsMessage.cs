using System.Text.Json.Serialization;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record DescribeApplicableIndividualAssessmentsMessage
{
    /// <summary>
    /// Amazon Resource Name (ARN) of a migration task on which you want to base the default list of individual assessments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationTaskArn")]
    public string? ReplicationTaskArn { get; init; }

    /// <summary>
    /// ARN of a replication instance on which you want to base the default list of individual assessments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceArn")]
    public string? ReplicationInstanceArn { get; init; }

    /// <summary>
    /// Amazon Resource Name (ARN) of a serverless replication on which you want to base the default list of individual assessments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationConfigArn")]
    public string? ReplicationConfigArn { get; init; }

    /// <summary>
    /// Name of a database engine that the specified replication instance supports as a source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceEngineName")]
    public string? SourceEngineName { get; init; }

    /// <summary>
    /// Name of a database engine that the specified replication instance supports as a target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetEngineName")]
    public string? TargetEngineName { get; init; }

    /// <summary>
    /// Name of the migration type that each provided individual assessment must support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MigrationType")]
    public MigrationTypeDescribeApplicableIndividualAssessmentsMessage? MigrationType { get; init; }

    /// <summary>
    /// Maximum number of records to include in the response. If more records exist than the specified MaxRecords value, a pagination token called a marker is included in the response so that the remaining results can be retrieved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxRecords")]
    public int? MaxRecords { get; init; }

    /// <summary>
    /// Optional pagination token provided by a previous request. If this parameter is specified, the response includes only records beyond the marker, up to the value specified by MaxRecords.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
