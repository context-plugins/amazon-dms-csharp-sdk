using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DeleteFleetAdvisorDatabasesRequest
{
    /// <summary>
    /// The IDs of the Fleet Advisor collector databases to delete.
    /// </summary>
    [JsonPropertyName("DatabaseIds")]
    public required IReadOnlyList<string> DatabaseIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteFleetAdvisorDatabasesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatabaseIds.ValueEquals(other.DatabaseIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatabaseIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
