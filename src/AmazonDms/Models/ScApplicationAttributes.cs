using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ScApplicationAttributes
{
    /// <summary>
    /// The path for the Amazon S3 bucket that the application uses for exporting assessment reports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BucketPath")]
    public string? S3BucketPath { get; init; }

    /// <summary>
    /// The ARN for the role the application uses to access its Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3BucketRoleArn")]
    public string? S3BucketRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
