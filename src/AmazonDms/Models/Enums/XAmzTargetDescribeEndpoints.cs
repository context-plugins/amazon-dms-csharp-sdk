using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEndpoints>))]
public sealed class XAmzTargetDescribeEndpoints : OpenStringEnum<XAmzTargetDescribeEndpoints>
{
    private XAmzTargetDescribeEndpoints(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEndpoints AmazonDmSv20160101DescribeEndpoints = new(
        "AmazonDMSv20160101.DescribeEndpoints");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeEndpoints,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeEndpoints => onAmazonDmSv20160101DescribeEndpoints(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeEndpoints, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeEndpoints) onAmazonDmSv20160101DescribeEndpoints();
        else otherwise(Value);
    }
}
