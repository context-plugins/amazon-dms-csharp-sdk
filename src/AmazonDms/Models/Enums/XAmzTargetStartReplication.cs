using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartReplication>))]
public sealed class XAmzTargetStartReplication : OpenStringEnum<XAmzTargetStartReplication>
{
    private XAmzTargetStartReplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartReplication AmazonDmSv20160101StartReplication = new(
        "AmazonDMSv20160101.StartReplication");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartReplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101StartReplication => onAmazonDmSv20160101StartReplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartReplication, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101StartReplication) onAmazonDmSv20160101StartReplication();
        else otherwise(Value);
    }
}
