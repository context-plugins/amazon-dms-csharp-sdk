using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ResourcePendingMaintenanceActions
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the DMS resource that the pending maintenance action applies to. For information about creating an ARN, see Constructing an Amazon Resource Name (ARN) for DMS in the DMS documentation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIdentifier")]
    public string? ResourceIdentifier { get; init; }

    /// <summary>
    /// Detailed information about the pending maintenance action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingMaintenanceActionDetails")]
    public IReadOnlyList<PendingMaintenanceAction>? PendingMaintenanceActionDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourcePendingMaintenanceActions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceIdentifier.ValueEquals(other.ResourceIdentifier)
            && PendingMaintenanceActionDetails.ValueEquals(other.PendingMaintenanceActionDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceIdentifier);
        hash.AddValue(PendingMaintenanceActionDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
