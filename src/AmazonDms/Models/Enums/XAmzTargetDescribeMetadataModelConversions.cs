using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMetadataModelConversions>))]
public sealed class XAmzTargetDescribeMetadataModelConversions : OpenStringEnum<XAmzTargetDescribeMetadataModelConversions>
{
    private XAmzTargetDescribeMetadataModelConversions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMetadataModelConversions AmazonDmSv20160101DescribeMetadataModelConversions = new(
        "AmazonDMSv20160101.DescribeMetadataModelConversions");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeMetadataModelConversions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeMetadataModelConversions => onAmazonDmSv20160101DescribeMetadataModelConversions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeMetadataModelConversions, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeMetadataModelConversions) onAmazonDmSv20160101DescribeMetadataModelConversions();
        else otherwise(Value);
    }
}
