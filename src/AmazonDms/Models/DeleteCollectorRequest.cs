using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DeleteCollectorRequest
{
    /// <summary>
    /// The reference ID of the Fleet Advisor collector to delete.
    /// </summary>
    [JsonPropertyName("CollectorReferencedId")]
    public required string CollectorReferencedId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
