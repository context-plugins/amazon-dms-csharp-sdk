using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record Event
{
    /// <summary>
    /// The identifier of an event source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceIdentifier")]
    public string? SourceIdentifier { get; init; }

    /// <summary>
    /// The type of DMS resource that generates events. Valid values: replication-instance | endpoint | replication-task
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceType")]
    public SourceTypeEvent? SourceType { get; init; }

    /// <summary>
    /// The event message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    /// <summary>
    /// The event categories available for the specified source type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventCategories")]
    public IReadOnlyList<string>? EventCategories { get; init; }

    /// <summary>
    /// The date of the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Event? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceIdentifier.ValueEquals(other.SourceIdentifier)
            && SourceType.ValueEquals(other.SourceType)
            && Message.ValueEquals(other.Message)
            && EventCategories.ValueEquals(other.EventCategories)
            && Date.ValueEquals(other.Date)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceIdentifier);
        hash.AddValue(SourceType);
        hash.AddValue(Message);
        hash.AddValue(EventCategories);
        hash.AddValue(Date);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
