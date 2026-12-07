using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateSubscriptionsToEventBridge>))]
public sealed class XAmzTargetUpdateSubscriptionsToEventBridge : OpenStringEnum<XAmzTargetUpdateSubscriptionsToEventBridge>
{
    private XAmzTargetUpdateSubscriptionsToEventBridge(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateSubscriptionsToEventBridge AmazonDmSv20160101UpdateSubscriptionsToEventBridge = new(
        "AmazonDMSv20160101.UpdateSubscriptionsToEventBridge");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101UpdateSubscriptionsToEventBridge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101UpdateSubscriptionsToEventBridge => onAmazonDmSv20160101UpdateSubscriptionsToEventBridge(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101UpdateSubscriptionsToEventBridge, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101UpdateSubscriptionsToEventBridge) onAmazonDmSv20160101UpdateSubscriptionsToEventBridge();
        else otherwise(Value);
    }
}
