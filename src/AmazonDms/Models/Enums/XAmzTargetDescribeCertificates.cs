using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeCertificates>))]
public sealed class XAmzTargetDescribeCertificates : OpenStringEnum<XAmzTargetDescribeCertificates>
{
    private XAmzTargetDescribeCertificates(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeCertificates AmazonDmSv20160101DescribeCertificates = new(
        "AmazonDMSv20160101.DescribeCertificates");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeCertificates,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeCertificates => onAmazonDmSv20160101DescribeCertificates(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeCertificates, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeCertificates) onAmazonDmSv20160101DescribeCertificates();
        else otherwise(Value);
    }
}
