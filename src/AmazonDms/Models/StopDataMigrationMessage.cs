using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record StopDataMigrationMessage
{
    /// <summary>
    /// The identifier (name or ARN) of the data migration to stop.
    /// </summary>
    [JsonPropertyName("DataMigrationIdentifier")]
    public required string DataMigrationIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
