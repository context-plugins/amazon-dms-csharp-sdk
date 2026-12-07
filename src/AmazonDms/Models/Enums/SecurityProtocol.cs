using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Set secure connection to a Kafka target endpoint using Transport Layer Security (TLS). Options include ssl-encryption, ssl-authentication, and sasl-ssl. sasl-ssl requires SaslUsername and SaslPassword.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SecurityProtocol>))]
public sealed class SecurityProtocol : OpenStringEnum<SecurityProtocol>
{
    private SecurityProtocol(string value) : base(value)
    {
    }

    public static readonly SecurityProtocol Plaintext = new("plaintext");

    public static readonly SecurityProtocol SslAuthentication = new("ssl-authentication");

    public static readonly SecurityProtocol SslEncryption = new("ssl-encryption");

    public static readonly SecurityProtocol SaslSsl = new("sasl-ssl");

    public TResult Match<TResult>(Func<TResult> onPlaintext,
        Func<TResult> onSslAuthentication,
        Func<TResult> onSslEncryption,
        Func<TResult> onSaslSsl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Plaintext => onPlaintext(),
            _ when this == SslAuthentication => onSslAuthentication(),
            _ when this == SslEncryption => onSslEncryption(),
            _ when this == SaslSsl => onSaslSsl(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlaintext,
        Action onSslAuthentication,
        Action onSslEncryption,
        Action onSaslSsl,
        Action<string> otherwise)
    {
        if (this == Plaintext) onPlaintext();
        else if (this == SslAuthentication) onSslAuthentication();
        else if (this == SslEncryption) onSslEncryption();
        else if (this == SaslSsl) onSaslSsl();
        else otherwise(Value);
    }
}
