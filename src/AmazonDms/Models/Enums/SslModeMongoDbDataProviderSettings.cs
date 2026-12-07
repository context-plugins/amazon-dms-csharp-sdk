using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The SSL mode used to connect to the MongoDB data provider. The default value is none.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SslModeMongoDbDataProviderSettings>))]
public sealed class SslModeMongoDbDataProviderSettings : OpenStringEnum<SslModeMongoDbDataProviderSettings>
{
    private SslModeMongoDbDataProviderSettings(string value) : base(value)
    {
    }

    public static readonly SslModeMongoDbDataProviderSettings None = new("none");

    public static readonly SslModeMongoDbDataProviderSettings Require = new("require");

    public static readonly SslModeMongoDbDataProviderSettings VerifyCa = new("verify-ca");

    public static readonly SslModeMongoDbDataProviderSettings VerifyFull = new("verify-full");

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
