using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartMetadataModelExportToTarget>))]
public sealed class XAmzTargetStartMetadataModelExportToTarget : OpenStringEnum<XAmzTargetStartMetadataModelExportToTarget>
{
    private XAmzTargetStartMetadataModelExportToTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartMetadataModelExportToTarget AmazonDmSv20160101StartMetadataModelExportToTarget = new(
        "AmazonDMSv20160101.StartMetadataModelExportToTarget");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartMetadataModelExportToTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101StartMetadataModelExportToTarget => onAmazonDmSv20160101StartMetadataModelExportToTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartMetadataModelExportToTarget, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101StartMetadataModelExportToTarget) onAmazonDmSv20160101StartMetadataModelExportToTarget();
        else otherwise(Value);
    }
}
