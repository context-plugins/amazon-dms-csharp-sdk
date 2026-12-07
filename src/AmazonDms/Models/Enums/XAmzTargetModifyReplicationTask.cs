using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyReplicationTask>))]
public sealed class XAmzTargetModifyReplicationTask : OpenStringEnum<XAmzTargetModifyReplicationTask>
{
    private XAmzTargetModifyReplicationTask(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyReplicationTask AmazonDmSv20160101ModifyReplicationTask = new(
        "AmazonDMSv20160101.ModifyReplicationTask");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ModifyReplicationTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101ModifyReplicationTask => onAmazonDmSv20160101ModifyReplicationTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ModifyReplicationTask, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ModifyReplicationTask) onAmazonDmSv20160101ModifyReplicationTask();
        else otherwise(Value);
    }
}
