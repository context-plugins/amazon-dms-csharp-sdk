using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartMetadataModelAssessment>))]
public sealed class XAmzTargetStartMetadataModelAssessment : OpenStringEnum<XAmzTargetStartMetadataModelAssessment>
{
    private XAmzTargetStartMetadataModelAssessment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartMetadataModelAssessment AmazonDmSv20160101StartMetadataModelAssessment = new(
        "AmazonDMSv20160101.StartMetadataModelAssessment");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartMetadataModelAssessment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101StartMetadataModelAssessment => onAmazonDmSv20160101StartMetadataModelAssessment(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartMetadataModelAssessment, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101StartMetadataModelAssessment) onAmazonDmSv20160101StartMetadataModelAssessment();
        else otherwise(Value);
    }
}
