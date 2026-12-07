using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDatabaseMigrationServiceDataMigrationApi>))]
public sealed class XAmzTargetAwsDatabaseMigrationServiceDataMigrationApi : OpenStringEnum<XAmzTargetAwsDatabaseMigrationServiceDataMigrationApi>
{
    private XAmzTargetAwsDatabaseMigrationServiceDataMigrationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDatabaseMigrationServiceDataMigrationApi AmazonDmSv20160101CreateDataMigration = new(
        "AmazonDMSv20160101.CreateDataMigration");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CreateDataMigration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101CreateDataMigration => onAmazonDmSv20160101CreateDataMigration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CreateDataMigration, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101CreateDataMigration) onAmazonDmSv20160101CreateDataMigration();
        else otherwise(Value);
    }
}
