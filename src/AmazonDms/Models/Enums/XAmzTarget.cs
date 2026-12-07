using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget AmazonDmSv20160101AddTagsToResource = new("AmazonDMSv20160101.AddTagsToResource");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101AddTagsToResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101AddTagsToResource => onAmazonDmSv20160101AddTagsToResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101AddTagsToResource, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101AddTagsToResource) onAmazonDmSv20160101AddTagsToResource();
        else otherwise(Value);
    }
}
