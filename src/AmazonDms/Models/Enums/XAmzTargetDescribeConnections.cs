using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeConnections>))]
public sealed class XAmzTargetDescribeConnections : OpenStringEnum<XAmzTargetDescribeConnections>
{
    private XAmzTargetDescribeConnections(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeConnections AmazonDmSv20160101DescribeConnections = new(
        "AmazonDMSv20160101.DescribeConnections");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeConnections,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeConnections => onAmazonDmSv20160101DescribeConnections(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeConnections, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeConnections) onAmazonDmSv20160101DescribeConnections();
        else otherwise(Value);
    }
}
