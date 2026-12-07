using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEventSubscriptions>))]
public sealed class XAmzTargetDescribeEventSubscriptions : OpenStringEnum<XAmzTargetDescribeEventSubscriptions>
{
    private XAmzTargetDescribeEventSubscriptions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEventSubscriptions AmazonDmSv20160101DescribeEventSubscriptions = new(
        "AmazonDMSv20160101.DescribeEventSubscriptions");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeEventSubscriptions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeEventSubscriptions => onAmazonDmSv20160101DescribeEventSubscriptions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeEventSubscriptions, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeEventSubscriptions) onAmazonDmSv20160101DescribeEventSubscriptions();
        else otherwise(Value);
    }
}
