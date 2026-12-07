using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateEndpoint>))]
public sealed class XAmzTargetCreateEndpoint : OpenStringEnum<XAmzTargetCreateEndpoint>
{
    private XAmzTargetCreateEndpoint(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateEndpoint AmazonDmSv20160101CreateEndpoint = new(
        "AmazonDMSv20160101.CreateEndpoint");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CreateEndpoint, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101CreateEndpoint => onAmazonDmSv20160101CreateEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CreateEndpoint, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101CreateEndpoint) onAmazonDmSv20160101CreateEndpoint();
        else otherwise(Value);
    }
}
