using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeReplicationInstanceTaskLogs>))]
public sealed class XAmzTargetDescribeReplicationInstanceTaskLogs : OpenStringEnum<XAmzTargetDescribeReplicationInstanceTaskLogs>
{
    private XAmzTargetDescribeReplicationInstanceTaskLogs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeReplicationInstanceTaskLogs AmazonDmSv20160101DescribeReplicationInstanceTaskLogs = new(
        "AmazonDMSv20160101.DescribeReplicationInstanceTaskLogs");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeReplicationInstanceTaskLogs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeReplicationInstanceTaskLogs => onAmazonDmSv20160101DescribeReplicationInstanceTaskLogs(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeReplicationInstanceTaskLogs, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeReplicationInstanceTaskLogs) onAmazonDmSv20160101DescribeReplicationInstanceTaskLogs();
        else otherwise(Value);
    }
}
