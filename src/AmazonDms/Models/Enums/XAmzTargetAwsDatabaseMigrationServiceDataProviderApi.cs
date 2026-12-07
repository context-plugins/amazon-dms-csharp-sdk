using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDatabaseMigrationServiceDataProviderApi>))]
public sealed class XAmzTargetAwsDatabaseMigrationServiceDataProviderApi : OpenStringEnum<XAmzTargetAwsDatabaseMigrationServiceDataProviderApi>
{
    private XAmzTargetAwsDatabaseMigrationServiceDataProviderApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDatabaseMigrationServiceDataProviderApi AmazonDmSv20160101CreateDataProvider = new(
        "AmazonDMSv20160101.CreateDataProvider");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CreateDataProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101CreateDataProvider => onAmazonDmSv20160101CreateDataProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CreateDataProvider, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101CreateDataProvider) onAmazonDmSv20160101CreateDataProvider();
        else otherwise(Value);
    }
}
