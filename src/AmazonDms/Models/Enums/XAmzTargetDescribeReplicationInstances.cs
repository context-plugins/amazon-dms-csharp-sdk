using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeReplicationInstances>))]
public sealed class XAmzTargetDescribeReplicationInstances : OpenStringEnum<XAmzTargetDescribeReplicationInstances>
{
    private XAmzTargetDescribeReplicationInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeReplicationInstances AmazonDmSv20160101DescribeReplicationInstances = new(
        "AmazonDMSv20160101.DescribeReplicationInstances");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeReplicationInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeReplicationInstances => onAmazonDmSv20160101DescribeReplicationInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeReplicationInstances, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeReplicationInstances) onAmazonDmSv20160101DescribeReplicationInstances();
        else otherwise(Value);
    }
}
