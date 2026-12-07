using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMetadataModelExportsAsScript>))]
public sealed class XAmzTargetDescribeMetadataModelExportsAsScript : OpenStringEnum<XAmzTargetDescribeMetadataModelExportsAsScript>
{
    private XAmzTargetDescribeMetadataModelExportsAsScript(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMetadataModelExportsAsScript AmazonDmSv20160101DescribeMetadataModelExportsAsScript = new(
        "AmazonDMSv20160101.DescribeMetadataModelExportsAsScript");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeMetadataModelExportsAsScript,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeMetadataModelExportsAsScript => onAmazonDmSv20160101DescribeMetadataModelExportsAsScript(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeMetadataModelExportsAsScript, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeMetadataModelExportsAsScript) onAmazonDmSv20160101DescribeMetadataModelExportsAsScript();
        else otherwise(Value);
    }
}
