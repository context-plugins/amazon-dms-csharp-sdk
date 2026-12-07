using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopDataMigration>))]
public sealed class XAmzTargetStopDataMigration : OpenStringEnum<XAmzTargetStopDataMigration>
{
    private XAmzTargetStopDataMigration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopDataMigration AmazonDmSv20160101StopDataMigration = new(
        "AmazonDMSv20160101.StopDataMigration");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StopDataMigration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101StopDataMigration => onAmazonDmSv20160101StopDataMigration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StopDataMigration, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101StopDataMigration) onAmazonDmSv20160101StopDataMigration();
        else otherwise(Value);
    }
}
