using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMetadataModelCreations>))]
public sealed class XAmzTargetDescribeMetadataModelCreations : OpenStringEnum<XAmzTargetDescribeMetadataModelCreations>
{
    private XAmzTargetDescribeMetadataModelCreations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMetadataModelCreations AmazonDmSv20160101DescribeMetadataModelCreations = new(
        "AmazonDMSv20160101.DescribeMetadataModelCreations");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeMetadataModelCreations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeMetadataModelCreations => onAmazonDmSv20160101DescribeMetadataModelCreations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeMetadataModelCreations, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeMetadataModelCreations) onAmazonDmSv20160101DescribeMetadataModelCreations();
        else otherwise(Value);
    }
}
