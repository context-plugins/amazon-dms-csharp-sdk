using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record EventCategoryGroup
{
    /// <summary>
    /// The type of DMS resource that generates events. Valid values: replication-instance | replication-server | security-group | replication-task
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceType")]
    public string? SourceType { get; init; }

    /// <summary>
    /// A list of event categories from a source type that you've chosen.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventCategories")]
    public IReadOnlyList<string>? EventCategories { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventCategoryGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceType.ValueEquals(other.SourceType)
            && EventCategories.ValueEquals(other.EventCategories)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceType);
        hash.AddValue(EventCategories);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
