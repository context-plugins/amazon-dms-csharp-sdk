using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Sets hostname verification for the certificate. This setting is supported in DMS version 3.5.1 and later.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SslEndpointIdentificationAlgorithm>))]
public sealed class SslEndpointIdentificationAlgorithm : OpenStringEnum<SslEndpointIdentificationAlgorithm>
{
    private SslEndpointIdentificationAlgorithm(string value) : base(value)
    {
    }

    public static readonly SslEndpointIdentificationAlgorithm None = new("none");

    public static readonly SslEndpointIdentificationAlgorithm Https = new("https");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onHttps, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Https => onHttps(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onHttps, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Https) onHttps();
        else otherwise(Value);
    }
}
