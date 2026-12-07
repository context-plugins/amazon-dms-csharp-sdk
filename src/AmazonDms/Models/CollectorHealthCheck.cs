using System.Text.Json.Serialization;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record CollectorHealthCheck
{
    /// <summary>
    /// The status of the Fleet Advisor collector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollectorStatus")]
    public CollectorStatus? CollectorStatus { get; init; }

    /// <summary>
    /// Whether the local collector can access its Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalCollectorS3Access")]
    public bool? LocalCollectorS3Access { get; init; }

    /// <summary>
    /// Whether the web collector can access its Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebCollectorS3Access")]
    public bool? WebCollectorS3Access { get; init; }

    /// <summary>
    /// Whether the role that you provided when creating the Fleet Advisor collector has sufficient permissions to access the Fleet Advisor web collector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebCollectorGrantedRoleBasedAccess")]
    public bool? WebCollectorGrantedRoleBasedAccess { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
