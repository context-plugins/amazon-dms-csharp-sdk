using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteConnection>))]
public sealed class XAmzTargetDeleteConnection : OpenStringEnum<XAmzTargetDeleteConnection>
{
    private XAmzTargetDeleteConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteConnection AmazonDmSv20160101DeleteConnection = new(
        "AmazonDMSv20160101.DeleteConnection");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteConnection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DeleteConnection => onAmazonDmSv20160101DeleteConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteConnection, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteConnection) onAmazonDmSv20160101DeleteConnection();
        else otherwise(Value);
    }
}
