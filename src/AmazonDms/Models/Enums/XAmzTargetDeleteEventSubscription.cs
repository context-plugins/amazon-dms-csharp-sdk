using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteEventSubscription>))]
public sealed class XAmzTargetDeleteEventSubscription : OpenStringEnum<XAmzTargetDeleteEventSubscription>
{
    private XAmzTargetDeleteEventSubscription(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteEventSubscription AmazonDmSv20160101DeleteEventSubscription = new(
        "AmazonDMSv20160101.DeleteEventSubscription");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteEventSubscription,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DeleteEventSubscription => onAmazonDmSv20160101DeleteEventSubscription(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteEventSubscription, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteEventSubscription) onAmazonDmSv20160101DeleteEventSubscription();
        else otherwise(Value);
    }
}
