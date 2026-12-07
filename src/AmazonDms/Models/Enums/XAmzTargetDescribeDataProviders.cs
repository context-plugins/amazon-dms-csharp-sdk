using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDataProviders>))]
public sealed class XAmzTargetDescribeDataProviders : OpenStringEnum<XAmzTargetDescribeDataProviders>
{
    private XAmzTargetDescribeDataProviders(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDataProviders AmazonDmSv20160101DescribeDataProviders = new(
        "AmazonDMSv20160101.DescribeDataProviders");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeDataProviders,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeDataProviders => onAmazonDmSv20160101DescribeDataProviders(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeDataProviders, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeDataProviders) onAmazonDmSv20160101DescribeDataProviders();
        else otherwise(Value);
    }
}
