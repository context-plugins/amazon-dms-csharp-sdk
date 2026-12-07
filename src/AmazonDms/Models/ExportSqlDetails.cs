using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ExportSqlDetails
{
    /// <summary>
    /// The Amazon S3 URI of the object that contains the ZIP archive with exported DDL scripts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3ObjectKey")]
    public string? S3ObjectKey { get; init; }

    /// <summary>
    /// The URL of the Amazon S3 object that contains the ZIP archive with exported DDL scripts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObjectURL")]
    public string? ObjectUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
