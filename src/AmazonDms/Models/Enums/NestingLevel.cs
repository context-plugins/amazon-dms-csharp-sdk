using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Specifies either document or table mode. Default value is "none". Specify "none" to use document mode. Specify "one" to use table mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NestingLevel>))]
public sealed class NestingLevel : OpenStringEnum<NestingLevel>
{
    private NestingLevel(string value) : base(value)
    {
    }

    public static readonly NestingLevel None = new("none");

    public static readonly NestingLevel One = new("one");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onOne, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == One => onOne(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onOne, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == One) onOne();
        else otherwise(Value);
    }
}
