using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMetadataModelImports>))]
public sealed class XAmzTargetDescribeMetadataModelImports : OpenStringEnum<XAmzTargetDescribeMetadataModelImports>
{
    private XAmzTargetDescribeMetadataModelImports(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMetadataModelImports AmazonDmSv20160101DescribeMetadataModelImports = new(
        "AmazonDMSv20160101.DescribeMetadataModelImports");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeMetadataModelImports,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeMetadataModelImports => onAmazonDmSv20160101DescribeMetadataModelImports(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeMetadataModelImports, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeMetadataModelImports) onAmazonDmSv20160101DescribeMetadataModelImports();
        else otherwise(Value);
    }
}
