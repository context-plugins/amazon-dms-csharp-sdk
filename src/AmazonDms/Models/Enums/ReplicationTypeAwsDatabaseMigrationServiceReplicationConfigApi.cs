using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The type of DMS Serverless replication to provision using this replication configuration. Possible values: "full-load" "cdc" "full-load-and-cdc"
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReplicationTypeAwsDatabaseMigrationServiceReplicationConfigApi>))]
public sealed class ReplicationTypeAwsDatabaseMigrationServiceReplicationConfigApi : OpenStringEnum<ReplicationTypeAwsDatabaseMigrationServiceReplicationConfigApi>
{
    private ReplicationTypeAwsDatabaseMigrationServiceReplicationConfigApi(string value) : base(value)
    {
    }

    public static readonly ReplicationTypeAwsDatabaseMigrationServiceReplicationConfigApi FullLoad = new("full-load");

    public static readonly ReplicationTypeAwsDatabaseMigrationServiceReplicationConfigApi Cdc = new("cdc");

    public static readonly ReplicationTypeAwsDatabaseMigrationServiceReplicationConfigApi FullLoadAndCdc = new(
        "full-load-and-cdc");

    public TResult Match<TResult>(Func<TResult> onFullLoad,
        Func<TResult> onCdc,
        Func<TResult> onFullLoadAndCdc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FullLoad => onFullLoad(),
            _ when this == Cdc => onCdc(),
            _ when this == FullLoadAndCdc => onFullLoadAndCdc(),
            _ => otherwise(Value)
        };

    public void Match(Action onFullLoad, Action onCdc, Action onFullLoadAndCdc, Action<string> otherwise)
    {
        if (this == FullLoad) onFullLoad();
        else if (this == Cdc) onCdc();
        else if (this == FullLoadAndCdc) onFullLoadAndCdc();
        else otherwise(Value);
    }
}
