using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTestConnection>))]
public sealed class XAmzTargetTestConnection : OpenStringEnum<XAmzTargetTestConnection>
{
    private XAmzTargetTestConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTestConnection AmazonDmSv20160101TestConnection = new(
        "AmazonDMSv20160101.TestConnection");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101TestConnection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101TestConnection => onAmazonDmSv20160101TestConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101TestConnection, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101TestConnection) onAmazonDmSv20160101TestConnection();
        else otherwise(Value);
    }
}
