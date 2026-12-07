using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartMetadataModelExportAsScript>))]
public sealed class XAmzTargetStartMetadataModelExportAsScript : OpenStringEnum<XAmzTargetStartMetadataModelExportAsScript>
{
    private XAmzTargetStartMetadataModelExportAsScript(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartMetadataModelExportAsScript AmazonDmSv20160101StartMetadataModelExportAsScript = new(
        "AmazonDMSv20160101.StartMetadataModelExportAsScript");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartMetadataModelExportAsScript,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101StartMetadataModelExportAsScript => onAmazonDmSv20160101StartMetadataModelExportAsScript(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartMetadataModelExportAsScript, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101StartMetadataModelExportAsScript) onAmazonDmSv20160101StartMetadataModelExportAsScript();
        else otherwise(Value);
    }
}
