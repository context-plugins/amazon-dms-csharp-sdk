using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeReplicationConfigs>))]
public sealed class XAmzTargetDescribeReplicationConfigs : OpenStringEnum<XAmzTargetDescribeReplicationConfigs>
{
    private XAmzTargetDescribeReplicationConfigs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeReplicationConfigs AmazonDmSv20160101DescribeReplicationConfigs = new(
        "AmazonDMSv20160101.DescribeReplicationConfigs");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeReplicationConfigs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeReplicationConfigs => onAmazonDmSv20160101DescribeReplicationConfigs(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeReplicationConfigs, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeReplicationConfigs) onAmazonDmSv20160101DescribeReplicationConfigs();
        else otherwise(Value);
    }
}
