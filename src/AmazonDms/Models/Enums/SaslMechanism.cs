using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// For SASL/SSL authentication, DMS supports the SCRAM-SHA-512 mechanism by default. DMS versions 3.5.0 and later also support the PLAIN mechanism. To use the PLAIN mechanism, set this parameter to PLAIN.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SaslMechanism>))]
public sealed class SaslMechanism : OpenStringEnum<SaslMechanism>
{
    private SaslMechanism(string value) : base(value)
    {
    }

    public static readonly SaslMechanism ScramSha512 = new("scram-sha-512");

    public static readonly SaslMechanism Plain = new("plain");

    public TResult Match<TResult>(Func<TResult> onScramSha512,
        Func<TResult> onPlain,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ScramSha512 => onScramSha512(),
            _ when this == Plain => onPlain(),
            _ => otherwise(Value)
        };

    public void Match(Action onScramSha512, Action onPlain, Action<string> otherwise)
    {
        if (this == ScramSha512) onScramSha512();
        else if (this == Plain) onPlain();
        else otherwise(Value);
    }
}
