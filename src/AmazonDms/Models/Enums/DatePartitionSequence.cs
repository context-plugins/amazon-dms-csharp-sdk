using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Identifies the sequence of the date format to use during folder partitioning. The default value is YYYYMMDD. Use this parameter when DatePartitionedEnabled is set to true.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DatePartitionSequence>))]
public sealed class DatePartitionSequence : OpenStringEnum<DatePartitionSequence>
{
    private DatePartitionSequence(string value) : base(value)
    {
    }

    public static readonly DatePartitionSequence Yyyymmdd = new("YYYYMMDD");

    public static readonly DatePartitionSequence Yyyymmddhh = new("YYYYMMDDHH");

    public static readonly DatePartitionSequence Yyyymm = new("YYYYMM");

    public static readonly DatePartitionSequence Mmyyyydd = new("MMYYYYDD");

    public static readonly DatePartitionSequence Ddmmyyyy = new("DDMMYYYY");

    public TResult Match<TResult>(Func<TResult> onYyyymmdd,
        Func<TResult> onYyyymmddhh,
        Func<TResult> onYyyymm,
        Func<TResult> onMmyyyydd,
        Func<TResult> onDdmmyyyy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Yyyymmdd => onYyyymmdd(),
            _ when this == Yyyymmddhh => onYyyymmddhh(),
            _ when this == Yyyymm => onYyyymm(),
            _ when this == Mmyyyydd => onMmyyyydd(),
            _ when this == Ddmmyyyy => onDdmmyyyy(),
            _ => otherwise(Value)
        };

    public void Match(Action onYyyymmdd,
        Action onYyyymmddhh,
        Action onYyyymm,
        Action onMmyyyydd,
        Action onDdmmyyyy,
        Action<string> otherwise)
    {
        if (this == Yyyymmdd) onYyyymmdd();
        else if (this == Yyyymmddhh) onYyyymmddhh();
        else if (this == Yyyymm) onYyyymm();
        else if (this == Mmyyyydd) onMmyyyydd();
        else if (this == Ddmmyyyy) onDdmmyyyy();
        else otherwise(Value);
    }
}
