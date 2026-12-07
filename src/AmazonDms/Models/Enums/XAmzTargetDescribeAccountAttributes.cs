using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAccountAttributes>))]
public sealed class XAmzTargetDescribeAccountAttributes : OpenStringEnum<XAmzTargetDescribeAccountAttributes>
{
    private XAmzTargetDescribeAccountAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAccountAttributes AmazonDmSv20160101DescribeAccountAttributes = new(
        "AmazonDMSv20160101.DescribeAccountAttributes");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeAccountAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeAccountAttributes => onAmazonDmSv20160101DescribeAccountAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeAccountAttributes, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeAccountAttributes) onAmazonDmSv20160101DescribeAccountAttributes();
        else otherwise(Value);
    }
}
