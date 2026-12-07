using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyDataMigration>))]
public sealed class XAmzTargetModifyDataMigration : OpenStringEnum<XAmzTargetModifyDataMigration>
{
    private XAmzTargetModifyDataMigration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyDataMigration AmazonDmSv20160101ModifyDataMigration = new(
        "AmazonDMSv20160101.ModifyDataMigration");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ModifyDataMigration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101ModifyDataMigration => onAmazonDmSv20160101ModifyDataMigration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ModifyDataMigration, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ModifyDataMigration) onAmazonDmSv20160101ModifyDataMigration();
        else otherwise(Value);
    }
}
