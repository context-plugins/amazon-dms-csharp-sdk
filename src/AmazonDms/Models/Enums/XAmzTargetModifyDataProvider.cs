using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyDataProvider>))]
public sealed class XAmzTargetModifyDataProvider : OpenStringEnum<XAmzTargetModifyDataProvider>
{
    private XAmzTargetModifyDataProvider(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyDataProvider AmazonDmSv20160101ModifyDataProvider = new(
        "AmazonDMSv20160101.ModifyDataProvider");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ModifyDataProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101ModifyDataProvider => onAmazonDmSv20160101ModifyDataProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ModifyDataProvider, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ModifyDataProvider) onAmazonDmSv20160101ModifyDataProvider();
        else otherwise(Value);
    }
}
