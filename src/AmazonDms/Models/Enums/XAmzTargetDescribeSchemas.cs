using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeSchemas>))]
public sealed class XAmzTargetDescribeSchemas : OpenStringEnum<XAmzTargetDescribeSchemas>
{
    private XAmzTargetDescribeSchemas(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeSchemas AmazonDmSv20160101DescribeSchemas = new(
        "AmazonDMSv20160101.DescribeSchemas");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeSchemas, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeSchemas => onAmazonDmSv20160101DescribeSchemas(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeSchemas, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeSchemas) onAmazonDmSv20160101DescribeSchemas();
        else otherwise(Value);
    }
}
