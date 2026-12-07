using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopReplicationTask>))]
public sealed class XAmzTargetStopReplicationTask : OpenStringEnum<XAmzTargetStopReplicationTask>
{
    private XAmzTargetStopReplicationTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopReplicationTask AmazonDmSv20160101StopReplicationTask = new(
        "AmazonDMSv20160101.StopReplicationTask");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StopReplicationTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101StopReplicationTask => onAmazonDmSv20160101StopReplicationTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StopReplicationTask, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101StopReplicationTask) onAmazonDmSv20160101StopReplicationTask();
        else otherwise(Value);
    }
}
