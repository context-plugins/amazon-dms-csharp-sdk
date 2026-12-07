using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The type of encoding you are using: RLE_DICTIONARY uses a combination of bit-packing and run-length encoding to store repeated values more efficiently. This is the default. PLAIN doesn't use encoding at all. Values are stored as they are. PLAIN_DICTIONARY builds a dictionary of the values encountered in a given column. The dictionary is stored in a dictionary page for each column chunk.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncodingType>))]
public sealed class EncodingType : OpenStringEnum<EncodingType>
{
    private EncodingType(string value) : base(value)
    {
    }

    public static readonly EncodingType Plain = new("plain");

    public static readonly EncodingType PlainDictionary = new("plain-dictionary");

    public static readonly EncodingType RleDictionary = new("rle-dictionary");

    public TResult Match<TResult>(Func<TResult> onPlain,
        Func<TResult> onPlainDictionary,
        Func<TResult> onRleDictionary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Plain => onPlain(),
            _ when this == PlainDictionary => onPlainDictionary(),
            _ when this == RleDictionary => onRleDictionary(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlain, Action onPlainDictionary, Action onRleDictionary, Action<string> otherwise)
    {
        if (this == Plain) onPlain();
        else if (this == PlainDictionary) onPlainDictionary();
        else if (this == RleDictionary) onRleDictionary();
        else otherwise(Value);
    }
}
