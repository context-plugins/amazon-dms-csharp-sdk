using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The connection to a Redis target endpoint using Transport Layer Security (TLS). Valid values include plaintext and ssl-encryption. The default is ssl-encryption. The ssl-encryption option makes an encrypted connection. Optionally, you can identify an Amazon Resource Name (ARN) for an SSL certificate authority (CA) using the SslCaCertificateArn setting. If an ARN isn't given for a CA, DMS uses the Amazon root CA. The plaintext option doesn't provide Transport Layer Security (TLS) encryption for traffic between endpoint and database.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SslSecurityProtocol>))]
public sealed class SslSecurityProtocol : OpenStringEnum<SslSecurityProtocol>
{
    private SslSecurityProtocol(string value) : base(value)
    {
    }

    public static readonly SslSecurityProtocol Plaintext = new("plaintext");

    public static readonly SslSecurityProtocol SslEncryption = new("ssl-encryption");

    public TResult Match<TResult>(Func<TResult> onPlaintext,
        Func<TResult> onSslEncryption,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Plaintext => onPlaintext(),
            _ when this == SslEncryption => onSslEncryption(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlaintext, Action onSslEncryption, Action<string> otherwise)
    {
        if (this == Plaintext) onPlaintext();
        else if (this == SslEncryption) onSslEncryption();
        else otherwise(Value);
    }
}
