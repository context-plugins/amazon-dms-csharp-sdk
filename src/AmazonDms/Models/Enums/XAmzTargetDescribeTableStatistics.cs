using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTableStatistics>))]
public sealed class XAmzTargetDescribeTableStatistics : OpenStringEnum<XAmzTargetDescribeTableStatistics>
{
    private XAmzTargetDescribeTableStatistics(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTableStatistics AmazonDmSv20160101DescribeTableStatistics = new(
        "AmazonDMSv20160101.DescribeTableStatistics");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeTableStatistics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeTableStatistics => onAmazonDmSv20160101DescribeTableStatistics(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeTableStatistics, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeTableStatistics) onAmazonDmSv20160101DescribeTableStatistics();
        else otherwise(Value);
    }
}
