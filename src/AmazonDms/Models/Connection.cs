using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record Connection
{
    /// <summary>
    /// The ARN of the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceArn")]
    public string? ReplicationInstanceArn { get; init; }

    /// <summary>
    /// The ARN string that uniquely identifies the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointArn")]
    public string? EndpointArn { get; init; }

    /// <summary>
    /// The connection status. This parameter can return one of the following values: "successful" "testing" "failed" "deleting"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The error message when the connection last failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastFailureMessage")]
    public string? LastFailureMessage { get; init; }

    /// <summary>
    /// The identifier of the endpoint. Identifiers must begin with a letter and must contain only ASCII letters, digits, and hyphens. They can't end with a hyphen or contain two consecutive hyphens.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointIdentifier")]
    public string? EndpointIdentifier { get; init; }

    /// <summary>
    /// The replication instance identifier. This parameter is stored as a lowercase string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationInstanceIdentifier")]
    public string? ReplicationInstanceIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
