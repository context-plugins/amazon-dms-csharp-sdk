using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyConversionConfiguration>))]
public sealed class XAmzTargetModifyConversionConfiguration : OpenStringEnum<XAmzTargetModifyConversionConfiguration>
{
    private XAmzTargetModifyConversionConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyConversionConfiguration AmazonDmSv20160101ModifyConversionConfiguration = new(
        "AmazonDMSv20160101.ModifyConversionConfiguration");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ModifyConversionConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101ModifyConversionConfiguration => onAmazonDmSv20160101ModifyConversionConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ModifyConversionConfiguration, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101ModifyConversionConfiguration) onAmazonDmSv20160101ModifyConversionConfiguration();
        else otherwise(Value);
    }
}
