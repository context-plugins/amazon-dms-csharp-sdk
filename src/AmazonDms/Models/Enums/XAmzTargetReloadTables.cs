using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetReloadTables>))]
public sealed class XAmzTargetReloadTables : OpenStringEnum<XAmzTargetReloadTables>
{
    private XAmzTargetReloadTables(string value) : base(value)
    {
    }

    public static readonly XAmzTargetReloadTables AmazonDmSv20160101ReloadTables = new(
        "AmazonDMSv20160101.ReloadTables");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ReloadTables, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101ReloadTables => onAmazonDmSv20160101ReloadTables(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ReloadTables, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ReloadTables) onAmazonDmSv20160101ReloadTables();
        else otherwise(Value);
    }
}
