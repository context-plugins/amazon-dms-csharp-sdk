using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DeleteDataProviderMessage
{
    /// <summary>
    /// The identifier of the data provider to delete.
    /// </summary>
    [JsonPropertyName("DataProviderIdentifier")]
    public required string DataProviderIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
