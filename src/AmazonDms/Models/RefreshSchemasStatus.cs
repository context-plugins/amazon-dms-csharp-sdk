using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record RefreshSchemasStatus
{
    /// <summary>
    /// The Amazon Resource Name (ARN) string that uniquely identifies the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointArn")]
    public string? EndpointArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceArn")]
    public string? ReplicationInstanceArn { get; init; }

    /// <summary>
    /// The status of the schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public Status? Status { get; init; }

    /// <summary>
    /// The date the schema was last refreshed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastRefreshDate")]
    public DateTimeOffset? LastRefreshDate { get; init; }

    /// <summary>
    /// The last failure message for the schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastFailureMessage")]
    public string? LastFailureMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
