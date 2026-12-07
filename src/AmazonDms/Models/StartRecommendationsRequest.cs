using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record StartRecommendationsRequest
{
    /// <summary>
    /// The identifier of the source database to analyze and provide recommendations for.
    /// </summary>
    [JsonPropertyName("DatabaseId")]
    public required string DatabaseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Settings")]
    public required RecommendationSettings Settings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
