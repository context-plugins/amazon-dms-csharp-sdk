using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartDataMigration>))]
public sealed class XAmzTargetStartDataMigration : OpenStringEnum<XAmzTargetStartDataMigration>
{
    private XAmzTargetStartDataMigration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartDataMigration AmazonDmSv20160101StartDataMigration = new(
        "AmazonDMSv20160101.StartDataMigration");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartDataMigration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101StartDataMigration => onAmazonDmSv20160101StartDataMigration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartDataMigration, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101StartDataMigration) onAmazonDmSv20160101StartDataMigration();
        else otherwise(Value);
    }
}
