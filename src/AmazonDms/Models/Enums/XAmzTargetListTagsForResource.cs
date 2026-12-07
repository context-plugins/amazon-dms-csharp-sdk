using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource AmazonDmSv20160101ListTagsForResource = new(
        "AmazonDMSv20160101.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101ListTagsForResource => onAmazonDmSv20160101ListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ListTagsForResource, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ListTagsForResource) onAmazonDmSv20160101ListTagsForResource();
        else otherwise(Value);
    }
}
