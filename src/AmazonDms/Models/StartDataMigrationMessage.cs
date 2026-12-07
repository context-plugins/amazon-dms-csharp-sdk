using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record StartDataMigrationMessage
{
    /// <summary>
    /// The identifier (name or ARN) of the data migration to start.
    /// </summary>
    [JsonPropertyName("DataMigrationIdentifier")]
    public required string DataMigrationIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the start type for the data migration. Valid values include start-replication, reload-target, and resume-processing.
    /// </summary>
    [JsonPropertyName("StartType")]
    public required StartType StartType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
