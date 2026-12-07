using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteReplicationTask>))]
public sealed class XAmzTargetDeleteReplicationTask : OpenStringEnum<XAmzTargetDeleteReplicationTask>
{
    private XAmzTargetDeleteReplicationTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteReplicationTask AmazonDmSv20160101DeleteReplicationTask = new(
        "AmazonDMSv20160101.DeleteReplicationTask");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteReplicationTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DeleteReplicationTask => onAmazonDmSv20160101DeleteReplicationTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteReplicationTask, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteReplicationTask) onAmazonDmSv20160101DeleteReplicationTask();
        else otherwise(Value);
    }
}
