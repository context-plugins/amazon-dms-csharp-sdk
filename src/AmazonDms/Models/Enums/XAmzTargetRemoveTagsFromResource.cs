using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveTagsFromResource>))]
public sealed class XAmzTargetRemoveTagsFromResource : OpenStringEnum<XAmzTargetRemoveTagsFromResource>
{
    private XAmzTargetRemoveTagsFromResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveTagsFromResource AmazonDmSv20160101RemoveTagsFromResource = new(
        "AmazonDMSv20160101.RemoveTagsFromResource");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101RemoveTagsFromResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101RemoveTagsFromResource => onAmazonDmSv20160101RemoveTagsFromResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101RemoveTagsFromResource, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101RemoveTagsFromResource) onAmazonDmSv20160101RemoveTagsFromResource();
        else otherwise(Value);
    }
}
