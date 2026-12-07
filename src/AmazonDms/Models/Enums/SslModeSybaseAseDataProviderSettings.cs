using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The SSL mode used to connect to the SAP ASE data provider. The default value is none.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SslModeSybaseAseDataProviderSettings>))]
public sealed class SslModeSybaseAseDataProviderSettings : OpenStringEnum<SslModeSybaseAseDataProviderSettings>
{
    private SslModeSybaseAseDataProviderSettings(string value) : base(value)
    {
    }

    public static readonly SslModeSybaseAseDataProviderSettings None = new("none");

    public static readonly SslModeSybaseAseDataProviderSettings Require = new("require");

    public static readonly SslModeSybaseAseDataProviderSettings VerifyCa = new("verify-ca");

    public static readonly SslModeSybaseAseDataProviderSettings VerifyFull = new("verify-full");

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
