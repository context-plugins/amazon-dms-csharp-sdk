using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetImportCertificate>))]
public sealed class XAmzTargetImportCertificate : OpenStringEnum<XAmzTargetImportCertificate>
{
    private XAmzTargetImportCertificate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetImportCertificate AmazonDmSv20160101ImportCertificate = new(
        "AmazonDMSv20160101.ImportCertificate");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ImportCertificate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101ImportCertificate => onAmazonDmSv20160101ImportCertificate(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ImportCertificate, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ImportCertificate) onAmazonDmSv20160101ImportCertificate();
        else otherwise(Value);
    }
}
