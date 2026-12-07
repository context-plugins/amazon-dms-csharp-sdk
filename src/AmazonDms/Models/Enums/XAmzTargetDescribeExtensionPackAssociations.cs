using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeExtensionPackAssociations>))]
public sealed class XAmzTargetDescribeExtensionPackAssociations : OpenStringEnum<XAmzTargetDescribeExtensionPackAssociations>
{
    private XAmzTargetDescribeExtensionPackAssociations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeExtensionPackAssociations AmazonDmSv20160101DescribeExtensionPackAssociations = new(
        "AmazonDMSv20160101.DescribeExtensionPackAssociations");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeExtensionPackAssociations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeExtensionPackAssociations => onAmazonDmSv20160101DescribeExtensionPackAssociations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeExtensionPackAssociations, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeExtensionPackAssociations) onAmazonDmSv20160101DescribeExtensionPackAssociations();
        else otherwise(Value);
    }
}
