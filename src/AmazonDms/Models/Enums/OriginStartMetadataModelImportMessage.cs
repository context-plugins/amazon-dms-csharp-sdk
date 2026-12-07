using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Specifies the metadata tree to import into. You cannot import from a virtual target data provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OriginStartMetadataModelImportMessage>))]
public sealed class OriginStartMetadataModelImportMessage : OpenStringEnum<OriginStartMetadataModelImportMessage>
{
    private OriginStartMetadataModelImportMessage(string value) : base(value)
    {
    }

    public static readonly OriginStartMetadataModelImportMessage Source = new("SOURCE");

    public static readonly OriginStartMetadataModelImportMessage Target = new("TARGET");

    public TResult Match<TResult>(Func<TResult> onSource, Func<TResult> onTarget, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Source => onSource(),
            _ when this == Target => onTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onSource, Action onTarget, Action<string> otherwise)
    {
        if (this == Source) onSource();
        else if (this == Target) onTarget();
        else otherwise(Value);
    }
}
