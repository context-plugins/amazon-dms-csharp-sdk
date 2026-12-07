using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record CreateFleetAdvisorCollectorRequest
{
    /// <summary>
    /// The name of your Fleet Advisor collector (for example, sample-collector).
    /// </summary>
    [JsonPropertyName("CollectorName")]
    public required string CollectorName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A summary description of your Fleet Advisor collector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The IAM role that grants permissions to access the specified Amazon S3 bucket.
    /// </summary>
    [JsonPropertyName("ServiceAccessRoleArn")]
    public required string ServiceAccessRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon S3 bucket that the Fleet Advisor collector uses to store inventory metadata.
    /// </summary>
    [JsonPropertyName("S3BucketName")]
    public required string S3BucketName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
