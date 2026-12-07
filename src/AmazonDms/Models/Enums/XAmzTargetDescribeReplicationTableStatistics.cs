using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeReplicationTableStatistics>))]
public sealed class XAmzTargetDescribeReplicationTableStatistics : OpenStringEnum<XAmzTargetDescribeReplicationTableStatistics>
{
    private XAmzTargetDescribeReplicationTableStatistics(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeReplicationTableStatistics AmazonDmSv20160101DescribeReplicationTableStatistics = new(
        "AmazonDMSv20160101.DescribeReplicationTableStatistics");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeReplicationTableStatistics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeReplicationTableStatistics => onAmazonDmSv20160101DescribeReplicationTableStatistics(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeReplicationTableStatistics, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeReplicationTableStatistics) onAmazonDmSv20160101DescribeReplicationTableStatistics();
        else otherwise(Value);
    }
}
