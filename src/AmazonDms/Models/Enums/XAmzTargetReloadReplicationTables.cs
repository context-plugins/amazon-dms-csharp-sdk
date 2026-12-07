using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetReloadReplicationTables>))]
public sealed class XAmzTargetReloadReplicationTables : OpenStringEnum<XAmzTargetReloadReplicationTables>
{
    private XAmzTargetReloadReplicationTables(string value) : base(value)
    {
    }

    public static readonly XAmzTargetReloadReplicationTables AmazonDmSv20160101ReloadReplicationTables = new(
        "AmazonDMSv20160101.ReloadReplicationTables");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ReloadReplicationTables,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101ReloadReplicationTables => onAmazonDmSv20160101ReloadReplicationTables(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ReloadReplicationTables, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ReloadReplicationTables) onAmazonDmSv20160101ReloadReplicationTables();
        else otherwise(Value);
    }
}
