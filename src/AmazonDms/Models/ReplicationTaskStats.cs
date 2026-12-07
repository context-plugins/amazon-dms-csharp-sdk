using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ReplicationTaskStats
{
    /// <summary>
    /// The percent complete for the full load migration task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullLoadProgressPercent")]
    public int? FullLoadProgressPercent { get; init; }

    /// <summary>
    /// The elapsed time of the task, in milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElapsedTimeMillis")]
    public int? ElapsedTimeMillis { get; init; }

    /// <summary>
    /// The number of tables loaded for this task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TablesLoaded")]
    public int? TablesLoaded { get; init; }

    /// <summary>
    /// The number of tables currently loading for this task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TablesLoading")]
    public int? TablesLoading { get; init; }

    /// <summary>
    /// The number of tables queued for this task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TablesQueued")]
    public int? TablesQueued { get; init; }

    /// <summary>
    /// The number of errors that have occurred during this task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TablesErrored")]
    public int? TablesErrored { get; init; }

    /// <summary>
    /// The date the replication task was started either with a fresh start or a target reload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FreshStartDate")]
    public DateTimeOffset? FreshStartDate { get; init; }

    /// <summary>
    /// The date the replication task was started either with a fresh start or a resume. For more information, see StartReplicationTaskType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// The date the replication task was stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StopDate")]
    public DateTimeOffset? StopDate { get; init; }

    /// <summary>
    /// The date the replication task full load was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullLoadStartDate")]
    public DateTimeOffset? FullLoadStartDate { get; init; }

    /// <summary>
    /// The date the replication task full load was completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullLoadFinishDate")]
    public DateTimeOffset? FullLoadFinishDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
