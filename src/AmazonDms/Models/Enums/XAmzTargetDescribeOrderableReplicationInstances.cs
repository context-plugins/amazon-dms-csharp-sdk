using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeOrderableReplicationInstances>))]
public sealed class XAmzTargetDescribeOrderableReplicationInstances : OpenStringEnum<XAmzTargetDescribeOrderableReplicationInstances>
{
    private XAmzTargetDescribeOrderableReplicationInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeOrderableReplicationInstances AmazonDmSv20160101DescribeOrderableReplicationInstances = new(
        "AmazonDMSv20160101.DescribeOrderableReplicationInstances");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeOrderableReplicationInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeOrderableReplicationInstances => onAmazonDmSv20160101DescribeOrderableReplicationInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeOrderableReplicationInstances, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeOrderableReplicationInstances) onAmazonDmSv20160101DescribeOrderableReplicationInstances();
        else otherwise(Value);
    }
}
