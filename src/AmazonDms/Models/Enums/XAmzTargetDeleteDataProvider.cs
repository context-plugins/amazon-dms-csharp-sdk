using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDataProvider>))]
public sealed class XAmzTargetDeleteDataProvider : OpenStringEnum<XAmzTargetDeleteDataProvider>
{
    private XAmzTargetDeleteDataProvider(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDataProvider AmazonDmSv20160101DeleteDataProvider = new(
        "AmazonDMSv20160101.DeleteDataProvider");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteDataProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DeleteDataProvider => onAmazonDmSv20160101DeleteDataProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteDataProvider, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteDataProvider) onAmazonDmSv20160101DeleteDataProvider();
        else otherwise(Value);
    }
}
