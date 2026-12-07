using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopReplication>))]
public sealed class XAmzTargetStopReplication : OpenStringEnum<XAmzTargetStopReplication>
{
    private XAmzTargetStopReplication(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopReplication AmazonDmSv20160101StopReplication = new(
        "AmazonDMSv20160101.StopReplication");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StopReplication, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101StopReplication => onAmazonDmSv20160101StopReplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StopReplication, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101StopReplication) onAmazonDmSv20160101StopReplication();
        else otherwise(Value);
    }
}
