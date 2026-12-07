using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Sets what datatype to map LONG values as. The default value is wstring.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MapLongVarcharAs>))]
public sealed class MapLongVarcharAs : OpenStringEnum<MapLongVarcharAs>
{
    private MapLongVarcharAs(string value) : base(value)
    {
    }

    public static readonly MapLongVarcharAs Wstring = new("wstring");

    public static readonly MapLongVarcharAs Clob = new("clob");

    public static readonly MapLongVarcharAs Nclob = new("nclob");

    public TResult Match<TResult>(Func<TResult> onWstring,
        Func<TResult> onClob,
        Func<TResult> onNclob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Wstring => onWstring(),
            _ when this == Clob => onClob(),
            _ when this == Nclob => onNclob(),
            _ => otherwise(Value)
        };

    public void Match(Action onWstring, Action onClob, Action onNclob, Action<string> otherwise)
    {
        if (this == Wstring) onWstring();
        else if (this == Clob) onClob();
        else if (this == Nclob) onNclob();
        else otherwise(Value);
    }
}
