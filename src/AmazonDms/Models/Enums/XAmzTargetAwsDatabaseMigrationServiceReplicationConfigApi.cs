using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDatabaseMigrationServiceReplicationConfigApi>))]
public sealed class XAmzTargetAwsDatabaseMigrationServiceReplicationConfigApi : OpenStringEnum<XAmzTargetAwsDatabaseMigrationServiceReplicationConfigApi>
{
    private XAmzTargetAwsDatabaseMigrationServiceReplicationConfigApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDatabaseMigrationServiceReplicationConfigApi AmazonDmSv20160101CreateReplicationConfig = new(
        "AmazonDMSv20160101.CreateReplicationConfig");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CreateReplicationConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101CreateReplicationConfig => onAmazonDmSv20160101CreateReplicationConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CreateReplicationConfig, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101CreateReplicationConfig) onAmazonDmSv20160101CreateReplicationConfig();
        else otherwise(Value);
    }
}
