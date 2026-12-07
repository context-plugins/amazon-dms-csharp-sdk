using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDatabaseMigrationServiceMetadataModelCreationApi>))]
public sealed class XAmzTargetAwsDatabaseMigrationServiceMetadataModelCreationApi : OpenStringEnum<XAmzTargetAwsDatabaseMigrationServiceMetadataModelCreationApi>
{
    private XAmzTargetAwsDatabaseMigrationServiceMetadataModelCreationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDatabaseMigrationServiceMetadataModelCreationApi AmazonDmSv20160101CancelMetadataModelCreation = new(
        "AmazonDMSv20160101.CancelMetadataModelCreation");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CancelMetadataModelCreation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101CancelMetadataModelCreation => onAmazonDmSv20160101CancelMetadataModelCreation(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CancelMetadataModelCreation, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101CancelMetadataModelCreation) onAmazonDmSv20160101CancelMetadataModelCreation();
        else otherwise(Value);
    }
}
