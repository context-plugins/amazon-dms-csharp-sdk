using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record ReloadReplicationTablesMessage
{
    /// <summary>
    /// The Amazon Resource Name of the replication config for which to reload tables.
    /// </summary>
    [JsonPropertyName("ReplicationConfigArn")]
    public required string ReplicationConfigArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of tables to reload.
    /// </summary>
    [JsonPropertyName("TablesToReload")]
    public required IReadOnlyList<TableToReload> TablesToReload
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Options for reload. Specify data-reload to reload the data and re-validate it if validation is enabled. Specify validate-only to re-validate the table. This option applies only when validation is enabled for the replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReloadOption")]
    public ReloadOptionAwsDatabaseMigrationServiceOperationsApi? ReloadOption { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReloadReplicationTablesMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationConfigArn.ValueEquals(other.ReplicationConfigArn)
            && TablesToReload.ValueEquals(other.TablesToReload)
            && ReloadOption.ValueEquals(other.ReloadOption)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationConfigArn);
        hash.AddValue(TablesToReload);
        hash.AddValue(ReloadOption);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
