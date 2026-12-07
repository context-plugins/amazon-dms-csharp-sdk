using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartMetadataModelConversion>))]
public sealed class XAmzTargetStartMetadataModelConversion : OpenStringEnum<XAmzTargetStartMetadataModelConversion>
{
    private XAmzTargetStartMetadataModelConversion(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartMetadataModelConversion AmazonDmSv20160101StartMetadataModelConversion = new(
        "AmazonDMSv20160101.StartMetadataModelConversion");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartMetadataModelConversion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101StartMetadataModelConversion => onAmazonDmSv20160101StartMetadataModelConversion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartMetadataModelConversion, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101StartMetadataModelConversion) onAmazonDmSv20160101StartMetadataModelConversion();
        else otherwise(Value);
    }
}
