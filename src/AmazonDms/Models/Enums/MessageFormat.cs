using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The output format for the records created on the endpoint. The message format is JSON (default) or JSON_UNFORMATTED (a single line with no tab).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageFormat>))]
public sealed class MessageFormat : OpenStringEnum<MessageFormat>
{
    private MessageFormat(string value) : base(value)
    {
    }

    public static readonly MessageFormat Json = new("json");

    public static readonly MessageFormat JsonUnformatted = new("json-unformatted");

    public TResult Match<TResult>(Func<TResult> onJson,
        Func<TResult> onJsonUnformatted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == JsonUnformatted => onJsonUnformatted(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onJsonUnformatted, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == JsonUnformatted) onJsonUnformatted();
        else otherwise(Value);
    }
}
