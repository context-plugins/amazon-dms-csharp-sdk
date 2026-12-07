using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyEventSubscription>))]
public sealed class XAmzTargetModifyEventSubscription : OpenStringEnum<XAmzTargetModifyEventSubscription>
{
    private XAmzTargetModifyEventSubscription(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyEventSubscription AmazonDmSv20160101ModifyEventSubscription = new(
        "AmazonDMSv20160101.ModifyEventSubscription");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ModifyEventSubscription,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101ModifyEventSubscription => onAmazonDmSv20160101ModifyEventSubscription(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ModifyEventSubscription, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ModifyEventSubscription) onAmazonDmSv20160101ModifyEventSubscription();
        else otherwise(Value);
    }
}
