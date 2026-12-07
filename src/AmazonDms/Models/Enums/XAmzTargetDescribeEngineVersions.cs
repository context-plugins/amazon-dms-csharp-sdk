using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEngineVersions>))]
public sealed class XAmzTargetDescribeEngineVersions : OpenStringEnum<XAmzTargetDescribeEngineVersions>
{
    private XAmzTargetDescribeEngineVersions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEngineVersions AmazonDmSv20160101DescribeEngineVersions = new(
        "AmazonDMSv20160101.DescribeEngineVersions");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeEngineVersions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeEngineVersions => onAmazonDmSv20160101DescribeEngineVersions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeEngineVersions, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeEngineVersions) onAmazonDmSv20160101DescribeEngineVersions();
        else otherwise(Value);
    }
}
