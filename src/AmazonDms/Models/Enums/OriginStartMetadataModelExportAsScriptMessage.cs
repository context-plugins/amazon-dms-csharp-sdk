using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Specifies the metadata tree to export from.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OriginStartMetadataModelExportAsScriptMessage>))]
public sealed class OriginStartMetadataModelExportAsScriptMessage : OpenStringEnum<OriginStartMetadataModelExportAsScriptMessage>
{
    private OriginStartMetadataModelExportAsScriptMessage(string value) : base(value)
    {
    }

    public static readonly OriginStartMetadataModelExportAsScriptMessage Source = new("SOURCE");

    public static readonly OriginStartMetadataModelExportAsScriptMessage Target = new("TARGET");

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
