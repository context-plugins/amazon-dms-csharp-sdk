using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The SSL mode used to connect to the MariaDB data provider. The default value is none.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SslModeMariaDbDataProviderSettings>))]
public sealed class SslModeMariaDbDataProviderSettings : OpenStringEnum<SslModeMariaDbDataProviderSettings>
{
    private SslModeMariaDbDataProviderSettings(string value) : base(value)
    {
    }

    public static readonly SslModeMariaDbDataProviderSettings None = new("none");

    public static readonly SslModeMariaDbDataProviderSettings Require = new("require");

    public static readonly SslModeMariaDbDataProviderSettings VerifyCa = new("verify-ca");

    public static readonly SslModeMariaDbDataProviderSettings VerifyFull = new("verify-full");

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
