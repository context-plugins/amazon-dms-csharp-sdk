using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateEventSubscription>))]
public sealed class XAmzTargetCreateEventSubscription : OpenStringEnum<XAmzTargetCreateEventSubscription>
{
    private XAmzTargetCreateEventSubscription(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateEventSubscription AmazonDmSv20160101CreateEventSubscription = new(
        "AmazonDMSv20160101.CreateEventSubscription");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CreateEventSubscription,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101CreateEventSubscription => onAmazonDmSv20160101CreateEventSubscription(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CreateEventSubscription, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101CreateEventSubscription) onAmazonDmSv20160101CreateEventSubscription();
        else otherwise(Value);
    }
}
