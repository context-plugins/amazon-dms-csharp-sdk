using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDatabaseMigrationServiceMetadataModelConversionApi>))]
public sealed class XAmzTargetAwsDatabaseMigrationServiceMetadataModelConversionApi : OpenStringEnum<XAmzTargetAwsDatabaseMigrationServiceMetadataModelConversionApi>
{
    private XAmzTargetAwsDatabaseMigrationServiceMetadataModelConversionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDatabaseMigrationServiceMetadataModelConversionApi AmazonDmSv20160101CancelMetadataModelConversion = new(
        "AmazonDMSv20160101.CancelMetadataModelConversion");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CancelMetadataModelConversion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101CancelMetadataModelConversion => onAmazonDmSv20160101CancelMetadataModelConversion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CancelMetadataModelConversion, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101CancelMetadataModelConversion) onAmazonDmSv20160101CancelMetadataModelConversion();
        else otherwise(Value);
    }
}
