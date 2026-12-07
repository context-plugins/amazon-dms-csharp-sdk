using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record CancelMetadataModelConversionMessage
{
    /// <summary>
    /// The migration project name or Amazon Resource Name (ARN).
    /// </summary>
    [JsonPropertyName("MigrationProjectIdentifier")]
    public required string MigrationProjectIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier for the metadata model conversion operation to cancel. This operation was initiated by StartMetadataModelConversion.
    /// </summary>
    [JsonPropertyName("RequestIdentifier")]
    public required string RequestIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
