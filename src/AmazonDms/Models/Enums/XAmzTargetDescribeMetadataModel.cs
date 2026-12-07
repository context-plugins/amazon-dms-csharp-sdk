using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMetadataModel>))]
public sealed class XAmzTargetDescribeMetadataModel : OpenStringEnum<XAmzTargetDescribeMetadataModel>
{
    private XAmzTargetDescribeMetadataModel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMetadataModel AmazonDmSv20160101DescribeMetadataModel = new(
        "AmazonDMSv20160101.DescribeMetadataModel");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeMetadataModel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeMetadataModel => onAmazonDmSv20160101DescribeMetadataModel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeMetadataModel, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeMetadataModel) onAmazonDmSv20160101DescribeMetadataModel();
        else otherwise(Value);
    }
}
