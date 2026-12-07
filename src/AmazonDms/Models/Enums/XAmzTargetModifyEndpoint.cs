using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyEndpoint>))]
public sealed class XAmzTargetModifyEndpoint : OpenStringEnum<XAmzTargetModifyEndpoint>
{
    private XAmzTargetModifyEndpoint(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyEndpoint AmazonDmSv20160101ModifyEndpoint = new(
        "AmazonDMSv20160101.ModifyEndpoint");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ModifyEndpoint, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101ModifyEndpoint => onAmazonDmSv20160101ModifyEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ModifyEndpoint, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ModifyEndpoint) onAmazonDmSv20160101ModifyEndpoint();
        else otherwise(Value);
    }
}
