using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEvents>))]
public sealed class XAmzTargetDescribeEvents : OpenStringEnum<XAmzTargetDescribeEvents>
{
    private XAmzTargetDescribeEvents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEvents AmazonDmSv20160101DescribeEvents = new(
        "AmazonDMSv20160101.DescribeEvents");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeEvents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeEvents => onAmazonDmSv20160101DescribeEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeEvents, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeEvents) onAmazonDmSv20160101DescribeEvents();
        else otherwise(Value);
    }
}
