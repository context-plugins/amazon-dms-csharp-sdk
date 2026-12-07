using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRefreshSchemas>))]
public sealed class XAmzTargetRefreshSchemas : OpenStringEnum<XAmzTargetRefreshSchemas>
{
    private XAmzTargetRefreshSchemas(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRefreshSchemas AmazonDmSv20160101RefreshSchemas = new(
        "AmazonDMSv20160101.RefreshSchemas");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101RefreshSchemas, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101RefreshSchemas => onAmazonDmSv20160101RefreshSchemas(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101RefreshSchemas, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101RefreshSchemas) onAmazonDmSv20160101RefreshSchemas();
        else otherwise(Value);
    }
}
