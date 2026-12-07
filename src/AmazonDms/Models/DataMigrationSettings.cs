using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DataMigrationSettings
{
    /// <summary>
    /// The number of parallel jobs that trigger parallel threads to unload the tables from the source, and then load them to the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfJobs")]
    public int? NumberOfJobs { get; init; }

    /// <summary>
    /// Whether to enable CloudWatch logging for the data migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudwatchLogsEnabled")]
    public bool? CloudwatchLogsEnabled { get; init; }

    /// <summary>
    /// A JSON-formatted string that defines what objects to include and exclude from the migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelectionRules")]
    public string? SelectionRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
