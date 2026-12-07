using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMetadataModelExportsToTarget>))]
public sealed class XAmzTargetDescribeMetadataModelExportsToTarget : OpenStringEnum<XAmzTargetDescribeMetadataModelExportsToTarget>
{
    private XAmzTargetDescribeMetadataModelExportsToTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMetadataModelExportsToTarget AmazonDmSv20160101DescribeMetadataModelExportsToTarget = new(
        "AmazonDMSv20160101.DescribeMetadataModelExportsToTarget");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeMetadataModelExportsToTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeMetadataModelExportsToTarget => onAmazonDmSv20160101DescribeMetadataModelExportsToTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeMetadataModelExportsToTarget, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeMetadataModelExportsToTarget) onAmazonDmSv20160101DescribeMetadataModelExportsToTarget();
        else otherwise(Value);
    }
}
