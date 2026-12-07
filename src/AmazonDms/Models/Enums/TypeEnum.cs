using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The type of endpoint. Valid values are source and target.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum String = new("string");

    public static readonly TypeEnum Boolean = new("boolean");

    public static readonly TypeEnum Integer = new("integer");

    public static readonly TypeEnum Enum = new("enum");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onBoolean,
        Func<TResult> onInteger,
        Func<TResult> onEnum,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Boolean => onBoolean(),
            _ when this == Integer => onInteger(),
            _ when this == Enum => onEnum(),
            _ => otherwise(Value)
        };

    public void Match(Action onString, Action onBoolean, Action onInteger, Action onEnum, Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Boolean) onBoolean();
        else if (this == Integer) onInteger();
        else if (this == Enum) onEnum();
        else otherwise(Value);
    }
}
