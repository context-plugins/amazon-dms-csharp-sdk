using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartReplicationTask>))]
public sealed class XAmzTargetStartReplicationTask : OpenStringEnum<XAmzTargetStartReplicationTask>
{
    private XAmzTargetStartReplicationTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartReplicationTask AmazonDmSv20160101StartReplicationTask = new(
        "AmazonDMSv20160101.StartReplicationTask");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartReplicationTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101StartReplicationTask => onAmazonDmSv20160101StartReplicationTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartReplicationTask, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101StartReplicationTask) onAmazonDmSv20160101StartReplicationTask();
        else otherwise(Value);
    }
}
