using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetMoveReplicationTask>))]
public sealed class XAmzTargetMoveReplicationTask : OpenStringEnum<XAmzTargetMoveReplicationTask>
{
    private XAmzTargetMoveReplicationTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetMoveReplicationTask AmazonDmSv20160101MoveReplicationTask = new(
        "AmazonDMSv20160101.MoveReplicationTask");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101MoveReplicationTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101MoveReplicationTask => onAmazonDmSv20160101MoveReplicationTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101MoveReplicationTask, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101MoveReplicationTask) onAmazonDmSv20160101MoveReplicationTask();
        else otherwise(Value);
    }
}
