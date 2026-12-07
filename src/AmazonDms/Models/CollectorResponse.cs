using System.Text.Json.Serialization;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record CollectorResponse
{
    /// <summary>
    /// The reference ID of the Fleet Advisor collector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollectorReferencedId")]
    public string? CollectorReferencedId { get; init; }

    /// <summary>
    /// The name of the Fleet Advisor collector .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollectorName")]
    public string? CollectorName { get; init; }

    /// <summary>
    /// The version of your Fleet Advisor collector, in semantic versioning format, for example 1.0.2
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollectorVersion")]
    public string? CollectorVersion { get; init; }

    /// <summary>
    /// Whether the collector version is up to date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VersionStatus")]
    public VersionStatus? VersionStatus { get; init; }

    /// <summary>
    /// A summary description of the Fleet Advisor collector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon S3 bucket that the Fleet Advisor collector uses to store inventory metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BucketName")]
    public string? S3BucketName { get; init; }

    /// <summary>
    /// The IAM role that grants permissions to access the specified Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceAccessRoleArn")]
    public string? ServiceAccessRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollectorHealthCheck")]
    public CollectorHealthCheck? CollectorHealthCheck { get; init; }

    /// <summary>
    /// The timestamp of the last time the collector received data, in the following format: 2022-01-24T19:04:02.596113Z
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastDataReceived")]
    public string? LastDataReceived { get; init; }

    /// <summary>
    /// The timestamp when DMS registered the collector, in the following format: 2022-01-24T19:04:02.596113Z
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegisteredDate")]
    public string? RegisteredDate { get; init; }

    /// <summary>
    /// The timestamp when you created the collector, in the following format: 2022-01-24T19:04:02.596113Z
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedDate")]
    public string? CreatedDate { get; init; }

    /// <summary>
    /// The timestamp when DMS last modified the collector, in the following format: 2022-01-24T19:04:02.596113Z
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModifiedDate")]
    public string? ModifiedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InventoryData")]
    public InventoryData? InventoryData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
