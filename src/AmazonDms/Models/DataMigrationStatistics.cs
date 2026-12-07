using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DataMigrationStatistics
{
    /// <summary>
    /// The number of tables loaded in the current data migration run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TablesLoaded")]
    public int? TablesLoaded { get; init; }

    /// <summary>
    /// The elapsed duration of the data migration run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElapsedTimeMillis")]
    public int? ElapsedTimeMillis { get; init; }

    /// <summary>
    /// The data migration's table loading progress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TablesLoading")]
    public int? TablesLoading { get; init; }

    /// <summary>
    /// The data migration's progress in the full-load migration phase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullLoadPercentage")]
    public int? FullLoadPercentage { get; init; }

    /// <summary>
    /// The current latency of the change data capture (CDC) operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CDCLatency")]
    public int? CdcLatency { get; init; }

    /// <summary>
    /// The number of tables that are waiting for processing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TablesQueued")]
    public int? TablesQueued { get; init; }

    /// <summary>
    /// The number of tables that DMS failed to process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TablesErrored")]
    public int? TablesErrored { get; init; }

    /// <summary>
    /// The time when the migration started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time when the migration stopped or failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StopTime")]
    public DateTimeOffset? StopTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
