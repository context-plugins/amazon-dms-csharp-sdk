using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeRefreshSchemasStatus>))]
public sealed class XAmzTargetDescribeRefreshSchemasStatus : OpenStringEnum<XAmzTargetDescribeRefreshSchemasStatus>
{
    private XAmzTargetDescribeRefreshSchemasStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeRefreshSchemasStatus AmazonDmSv20160101DescribeRefreshSchemasStatus = new(
        "AmazonDMSv20160101.DescribeRefreshSchemasStatus");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeRefreshSchemasStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeRefreshSchemasStatus => onAmazonDmSv20160101DescribeRefreshSchemasStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeRefreshSchemasStatus, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeRefreshSchemasStatus) onAmazonDmSv20160101DescribeRefreshSchemasStatus();
        else otherwise(Value);
    }
}
