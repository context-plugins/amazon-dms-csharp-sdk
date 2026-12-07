using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Specifies the default behavior of the replication's handling of PostgreSQL- compatible endpoints that require some additional configuration, such as Babelfish endpoints.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DatabaseMode>))]
public sealed class DatabaseMode : OpenStringEnum<DatabaseMode>
{
    private DatabaseMode(string value) : base(value)
    {
    }

    public static readonly DatabaseMode Default = new("default");

    public static readonly DatabaseMode Babelfish = new("babelfish");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onBabelfish,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Babelfish => onBabelfish(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onBabelfish, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Babelfish) onBabelfish();
        else otherwise(Value);
    }
}
