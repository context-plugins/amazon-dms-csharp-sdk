using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ExportMetadataModelAssessmentResultEntry
{
    /// <summary>
    /// The object key for the object containing the exported metadata model assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3ObjectKey")]
    public string? S3ObjectKey { get; init; }

    /// <summary>
    /// The URL for the object containing the exported metadata model assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObjectURL")]
    public string? ObjectUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
