using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// An optional parameter to use GZIP to compress the target files. Set to GZIP to compress the target files. Either set this parameter to NONE (the default) or don't use it to leave the files uncompressed. This parameter applies to both .csv and .parquet file formats.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CompressionType>))]
public sealed class CompressionType : OpenStringEnum<CompressionType>
{
    private CompressionType(string value) : base(value)
    {
    }

    public static readonly CompressionType None = new("none");

    public static readonly CompressionType Gzip = new("gzip");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onGzip, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Gzip => onGzip(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onGzip, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Gzip) onGzip();
        else otherwise(Value);
    }
}
