using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEndpointTypes>))]
public sealed class XAmzTargetDescribeEndpointTypes : OpenStringEnum<XAmzTargetDescribeEndpointTypes>
{
    private XAmzTargetDescribeEndpointTypes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEndpointTypes AmazonDmSv20160101DescribeEndpointTypes = new(
        "AmazonDMSv20160101.DescribeEndpointTypes");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeEndpointTypes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeEndpointTypes => onAmazonDmSv20160101DescribeEndpointTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeEndpointTypes, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeEndpointTypes) onAmazonDmSv20160101DescribeEndpointTypes();
        else otherwise(Value);
    }
}
