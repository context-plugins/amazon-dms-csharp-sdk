using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteEndpoint>))]
public sealed class XAmzTargetDeleteEndpoint : OpenStringEnum<XAmzTargetDeleteEndpoint>
{
    private XAmzTargetDeleteEndpoint(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteEndpoint AmazonDmSv20160101DeleteEndpoint = new(
        "AmazonDMSv20160101.DeleteEndpoint");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteEndpoint, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DeleteEndpoint => onAmazonDmSv20160101DeleteEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteEndpoint, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteEndpoint) onAmazonDmSv20160101DeleteEndpoint();
        else otherwise(Value);
    }
}
