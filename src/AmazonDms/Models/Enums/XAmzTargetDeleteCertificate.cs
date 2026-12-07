using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCertificate>))]
public sealed class XAmzTargetDeleteCertificate : OpenStringEnum<XAmzTargetDeleteCertificate>
{
    private XAmzTargetDeleteCertificate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCertificate AmazonDmSv20160101DeleteCertificate = new(
        "AmazonDMSv20160101.DeleteCertificate");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteCertificate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DeleteCertificate => onAmazonDmSv20160101DeleteCertificate(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteCertificate, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteCertificate) onAmazonDmSv20160101DeleteCertificate();
        else otherwise(Value);
    }
}
