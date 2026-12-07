using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record SourceDataSetting
{
    /// <summary>
    /// The change data capture (CDC) start position for the source data provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CDCStartPosition")]
    public string? CdcStartPosition { get; init; }

    /// <summary>
    /// The change data capture (CDC) start time for the source data provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CDCStartTime")]
    public DateTimeOffset? CdcStartTime { get; init; }

    /// <summary>
    /// The change data capture (CDC) stop time for the source data provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CDCStopTime")]
    public DateTimeOffset? CdcStopTime { get; init; }

    /// <summary>
    /// The name of the replication slot on the source data provider. This attribute is only valid for a PostgreSQL or Aurora PostgreSQL source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlotName")]
    public string? SlotName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
