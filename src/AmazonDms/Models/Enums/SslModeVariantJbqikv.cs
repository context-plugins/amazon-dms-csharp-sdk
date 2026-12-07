using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The SSL mode used to connect to the endpoint. The default value is none.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SslModeVariantJbqikv>))]
public sealed class SslModeVariantJbqikv : OpenStringEnum<SslModeVariantJbqikv>
{
    private SslModeVariantJbqikv(string value) : base(value)
    {
    }

    public static readonly SslModeVariantJbqikv None = new("none");

    public static readonly SslModeVariantJbqikv Require = new("require");

    public static readonly SslModeVariantJbqikv VerifyCa = new("verify-ca");

    public static readonly SslModeVariantJbqikv VerifyFull = new("verify-full");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onRequire,
        Func<TResult> onVerifyCa,
        Func<TResult> onVerifyFull,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Require => onRequire(),
            _ when this == VerifyCa => onVerifyCa(),
            _ when this == VerifyFull => onVerifyFull(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onRequire, Action onVerifyCa, Action onVerifyFull, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Require) onRequire();
        else if (this == VerifyCa) onVerifyCa();
        else if (this == VerifyFull) onVerifyFull();
        else otherwise(Value);
    }
}
