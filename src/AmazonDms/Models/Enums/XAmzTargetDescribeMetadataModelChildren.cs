using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMetadataModelChildren>))]
public sealed class XAmzTargetDescribeMetadataModelChildren : OpenStringEnum<XAmzTargetDescribeMetadataModelChildren>
{
    private XAmzTargetDescribeMetadataModelChildren(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMetadataModelChildren AmazonDmSv20160101DescribeMetadataModelChildren = new(
        "AmazonDMSv20160101.DescribeMetadataModelChildren");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeMetadataModelChildren,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeMetadataModelChildren => onAmazonDmSv20160101DescribeMetadataModelChildren(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeMetadataModelChildren, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeMetadataModelChildren) onAmazonDmSv20160101DescribeMetadataModelChildren();
        else otherwise(Value);
    }
}
