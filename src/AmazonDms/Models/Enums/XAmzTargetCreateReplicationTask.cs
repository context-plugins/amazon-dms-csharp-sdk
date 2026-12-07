using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateReplicationTask>))]
public sealed class XAmzTargetCreateReplicationTask : OpenStringEnum<XAmzTargetCreateReplicationTask>
{
    private XAmzTargetCreateReplicationTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateReplicationTask AmazonDmSv20160101CreateReplicationTask = new(
        "AmazonDMSv20160101.CreateReplicationTask");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CreateReplicationTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101CreateReplicationTask => onAmazonDmSv20160101CreateReplicationTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CreateReplicationTask, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101CreateReplicationTask) onAmazonDmSv20160101CreateReplicationTask();
        else otherwise(Value);
    }
}
