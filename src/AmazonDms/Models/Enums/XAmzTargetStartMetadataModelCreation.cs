using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartMetadataModelCreation>))]
public sealed class XAmzTargetStartMetadataModelCreation : OpenStringEnum<XAmzTargetStartMetadataModelCreation>
{
    private XAmzTargetStartMetadataModelCreation(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartMetadataModelCreation AmazonDmSv20160101StartMetadataModelCreation = new(
        "AmazonDMSv20160101.StartMetadataModelCreation");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartMetadataModelCreation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101StartMetadataModelCreation => onAmazonDmSv20160101StartMetadataModelCreation(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartMetadataModelCreation, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101StartMetadataModelCreation) onAmazonDmSv20160101StartMetadataModelCreation();
        else otherwise(Value);
    }
}
