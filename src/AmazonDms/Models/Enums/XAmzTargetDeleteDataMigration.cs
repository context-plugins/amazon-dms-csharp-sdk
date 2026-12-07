using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDataMigration>))]
public sealed class XAmzTargetDeleteDataMigration : OpenStringEnum<XAmzTargetDeleteDataMigration>
{
    private XAmzTargetDeleteDataMigration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDataMigration AmazonDmSv20160101DeleteDataMigration = new(
        "AmazonDMSv20160101.DeleteDataMigration");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteDataMigration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DeleteDataMigration => onAmazonDmSv20160101DeleteDataMigration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteDataMigration, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteDataMigration) onAmazonDmSv20160101DeleteDataMigration();
        else otherwise(Value);
    }
}
