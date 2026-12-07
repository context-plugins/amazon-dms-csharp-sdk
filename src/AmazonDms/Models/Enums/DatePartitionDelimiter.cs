using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Specifies a date separating delimiter to use during folder partitioning. The default value is SLASH. Use this parameter when DatePartitionedEnabled is set to true.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DatePartitionDelimiter>))]
public sealed class DatePartitionDelimiter : OpenStringEnum<DatePartitionDelimiter>
{
    private DatePartitionDelimiter(string value) : base(value)
    {
    }

    public static readonly DatePartitionDelimiter Slash = new("SLASH");

    public static readonly DatePartitionDelimiter Underscore = new("UNDERSCORE");

    public static readonly DatePartitionDelimiter Dash = new("DASH");

    public static readonly DatePartitionDelimiter None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onSlash,
        Func<TResult> onUnderscore,
        Func<TResult> onDash,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Slash => onSlash(),
            _ when this == Underscore => onUnderscore(),
            _ when this == Dash => onDash(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onSlash, Action onUnderscore, Action onDash, Action onNone, Action<string> otherwise)
    {
        if (this == Slash) onSlash();
        else if (this == Underscore) onUnderscore();
        else if (this == Dash) onDash();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
