using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEndpointSettings>))]
public sealed class XAmzTargetDescribeEndpointSettings : OpenStringEnum<XAmzTargetDescribeEndpointSettings>
{
    private XAmzTargetDescribeEndpointSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEndpointSettings AmazonDmSv20160101DescribeEndpointSettings = new(
        "AmazonDMSv20160101.DescribeEndpointSettings");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeEndpointSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeEndpointSettings => onAmazonDmSv20160101DescribeEndpointSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeEndpointSettings, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeEndpointSettings) onAmazonDmSv20160101DescribeEndpointSettings();
        else otherwise(Value);
    }
}
