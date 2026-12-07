using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DescribeConversionConfigurationResponse
{
    /// <summary>
    /// The name or Amazon Resource Name (ARN) for the schema conversion project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MigrationProjectIdentifier")]
    public string? MigrationProjectIdentifier { get; init; }

    /// <summary>
    /// A JSON string that contains the schema conversion settings for the migration project. For the format and available settings, see Specifying schema conversion settings for migration projects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConversionConfiguration")]
    public string? ConversionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
