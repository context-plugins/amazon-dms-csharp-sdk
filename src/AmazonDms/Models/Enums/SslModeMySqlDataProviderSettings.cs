using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The SSL mode used to connect to the MySQL data provider. The default value is none.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SslModeMySqlDataProviderSettings>))]
public sealed class SslModeMySqlDataProviderSettings : OpenStringEnum<SslModeMySqlDataProviderSettings>
{
    private SslModeMySqlDataProviderSettings(string value) : base(value)
    {
    }

    public static readonly SslModeMySqlDataProviderSettings None = new("none");

    public static readonly SslModeMySqlDataProviderSettings Require = new("require");

    public static readonly SslModeMySqlDataProviderSettings VerifyCa = new("verify-ca");

    public static readonly SslModeMySqlDataProviderSettings VerifyFull = new("verify-full");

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
