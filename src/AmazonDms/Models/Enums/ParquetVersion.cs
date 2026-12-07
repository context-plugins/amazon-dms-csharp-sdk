using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The version of the Apache Parquet format that you want to use: parquet_1_0 (the default) or parquet_2_0.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParquetVersion>))]
public sealed class ParquetVersion : OpenStringEnum<ParquetVersion>
{
    private ParquetVersion(string value) : base(value)
    {
    }

    public static readonly ParquetVersion Parquet10 = new("parquet-1-0");

    public static readonly ParquetVersion Parquet20 = new("parquet-2-0");

    public TResult Match<TResult>(Func<TResult> onParquet10,
        Func<TResult> onParquet20,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Parquet10 => onParquet10(),
            _ when this == Parquet20 => onParquet20(),
            _ => otherwise(Value)
        };

    public void Match(Action onParquet10, Action onParquet20, Action<string> otherwise)
    {
        if (this == Parquet10) onParquet10();
        else if (this == Parquet20) onParquet20();
        else otherwise(Value);
    }
}
