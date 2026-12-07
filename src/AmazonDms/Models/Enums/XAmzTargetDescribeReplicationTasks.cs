using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeReplicationTasks>))]
public sealed class XAmzTargetDescribeReplicationTasks : OpenStringEnum<XAmzTargetDescribeReplicationTasks>
{
    private XAmzTargetDescribeReplicationTasks(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeReplicationTasks AmazonDmSv20160101DescribeReplicationTasks = new(
        "AmazonDMSv20160101.DescribeReplicationTasks");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeReplicationTasks,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeReplicationTasks => onAmazonDmSv20160101DescribeReplicationTasks(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeReplicationTasks, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeReplicationTasks) onAmazonDmSv20160101DescribeReplicationTasks();
        else otherwise(Value);
    }
}
