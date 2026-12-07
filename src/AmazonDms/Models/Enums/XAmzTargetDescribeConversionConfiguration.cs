using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeConversionConfiguration>))]
public sealed class XAmzTargetDescribeConversionConfiguration : OpenStringEnum<XAmzTargetDescribeConversionConfiguration>
{
    private XAmzTargetDescribeConversionConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeConversionConfiguration AmazonDmSv20160101DescribeConversionConfiguration = new(
        "AmazonDMSv20160101.DescribeConversionConfiguration");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeConversionConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeConversionConfiguration => onAmazonDmSv20160101DescribeConversionConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeConversionConfiguration, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeConversionConfiguration) onAmazonDmSv20160101DescribeConversionConfiguration();
        else otherwise(Value);
    }
}
