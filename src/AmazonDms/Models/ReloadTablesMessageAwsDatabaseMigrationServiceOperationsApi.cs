using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record ReloadTablesMessageAwsDatabaseMigrationServiceOperationsApi
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the replication task.
    /// </summary>
    [JsonPropertyName("ReplicationTaskArn")]
    public required string ReplicationTaskArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name and schema of the table to be reloaded.
    /// </summary>
    [JsonPropertyName("TablesToReload")]
    public required IReadOnlyList<TableToReload> TablesToReload
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Options for reload. Specify data-reload to reload the data and re-validate it if validation is enabled. Specify validate-only to re-validate the table. This option applies only when validation is enabled for the task. Valid values: data-reload, validate-only Default value is data-reload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReloadOption")]
    public ReloadOptionReloadTablesMessage? ReloadOption { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReloadTablesMessageAwsDatabaseMigrationServiceOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationTaskArn.ValueEquals(other.ReplicationTaskArn)
            && TablesToReload.ValueEquals(other.TablesToReload)
            && ReloadOption.ValueEquals(other.ReloadOption)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationTaskArn);
        hash.AddValue(TablesToReload);
        hash.AddValue(ReloadOption);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
