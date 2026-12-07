using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEventCategories>))]
public sealed class XAmzTargetDescribeEventCategories : OpenStringEnum<XAmzTargetDescribeEventCategories>
{
    private XAmzTargetDescribeEventCategories(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEventCategories AmazonDmSv20160101DescribeEventCategories = new(
        "AmazonDMSv20160101.DescribeEventCategories");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeEventCategories,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeEventCategories => onAmazonDmSv20160101DescribeEventCategories(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeEventCategories, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeEventCategories) onAmazonDmSv20160101DescribeEventCategories();
        else otherwise(Value);
    }
}
