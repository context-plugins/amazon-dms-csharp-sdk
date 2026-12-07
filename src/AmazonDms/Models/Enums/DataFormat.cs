using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The format of the data that you want to use for output. You can choose one of the following: csv : This is a row-based file format with comma-separated values (.csv). parquet : Apache Parquet (.parquet) is a columnar storage file format that features efficient compression and provides faster query response.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataFormat>))]
public sealed class DataFormat : OpenStringEnum<DataFormat>
{
    private DataFormat(string value) : base(value)
    {
    }

    public static readonly DataFormat Csv = new("csv");

    public static readonly DataFormat Parquet = new("parquet");

    public TResult Match<TResult>(Func<TResult> onCsv, Func<TResult> onParquet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Csv => onCsv(),
            _ when this == Parquet => onParquet(),
            _ => otherwise(Value)
        };

    public void Match(Action onCsv, Action onParquet, Action<string> otherwise)
    {
        if (this == Csv) onCsv();
        else if (this == Parquet) onParquet();
        else otherwise(Value);
    }
}
