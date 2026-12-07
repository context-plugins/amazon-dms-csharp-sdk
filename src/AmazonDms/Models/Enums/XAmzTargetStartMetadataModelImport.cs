using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartMetadataModelImport>))]
public sealed class XAmzTargetStartMetadataModelImport : OpenStringEnum<XAmzTargetStartMetadataModelImport>
{
    private XAmzTargetStartMetadataModelImport(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartMetadataModelImport AmazonDmSv20160101StartMetadataModelImport = new(
        "AmazonDMSv20160101.StartMetadataModelImport");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartMetadataModelImport,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101StartMetadataModelImport => onAmazonDmSv20160101StartMetadataModelImport(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartMetadataModelImport, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101StartMetadataModelImport) onAmazonDmSv20160101StartMetadataModelImport();
        else otherwise(Value);
    }
}
