using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Specifies whether the length of a character column is in bytes or in characters. To indicate that the character column length is in characters, set this attribute to CHAR. Otherwise, the character column length is in bytes. Example: charLengthSemantics=CHAR;
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CharLengthSemantics>))]
public sealed class CharLengthSemantics : OpenStringEnum<CharLengthSemantics>
{
    private CharLengthSemantics(string value) : base(value)
    {
    }

    public static readonly CharLengthSemantics Default = new("default");

    public static readonly CharLengthSemantics Char = new("char");

    public static readonly CharLengthSemantics Byte = new("byte");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onChar,
        Func<TResult> onByte,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Char => onChar(),
            _ when this == Byte => onByte(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onChar, Action onByte, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Char) onChar();
        else if (this == Byte) onByte();
        else otherwise(Value);
    }
}
