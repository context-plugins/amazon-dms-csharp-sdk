using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetExportMetadataModelAssessment>))]
public sealed class XAmzTargetExportMetadataModelAssessment : OpenStringEnum<XAmzTargetExportMetadataModelAssessment>
{
    private XAmzTargetExportMetadataModelAssessment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetExportMetadataModelAssessment AmazonDmSv20160101ExportMetadataModelAssessment = new(
        "AmazonDMSv20160101.ExportMetadataModelAssessment");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ExportMetadataModelAssessment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101ExportMetadataModelAssessment => onAmazonDmSv20160101ExportMetadataModelAssessment(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ExportMetadataModelAssessment, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101ExportMetadataModelAssessment) onAmazonDmSv20160101ExportMetadataModelAssessment();
        else otherwise(Value);
    }
}
