using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Specifies the plugin to use to create a replication slot. The default value is pglogical.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PluginName>))]
public sealed class PluginName : OpenStringEnum<PluginName>
{
    private PluginName(string value) : base(value)
    {
    }

    public static readonly PluginName NoPreference = new("no-preference");

    public static readonly PluginName TestDecoding = new("test-decoding");

    public static readonly PluginName Pglogical = new("pglogical");

    public TResult Match<TResult>(Func<TResult> onNoPreference,
        Func<TResult> onTestDecoding,
        Func<TResult> onPglogical,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoPreference => onNoPreference(),
            _ when this == TestDecoding => onTestDecoding(),
            _ when this == Pglogical => onPglogical(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoPreference, Action onTestDecoding, Action onPglogical, Action<string> otherwise)
    {
        if (this == NoPreference) onNoPreference();
        else if (this == TestDecoding) onTestDecoding();
        else if (this == Pglogical) onPglogical();
        else otherwise(Value);
    }
}
