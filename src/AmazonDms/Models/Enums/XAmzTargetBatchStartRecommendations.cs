using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchStartRecommendations>))]
public sealed class XAmzTargetBatchStartRecommendations : OpenStringEnum<XAmzTargetBatchStartRecommendations>
{
    private XAmzTargetBatchStartRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchStartRecommendations AmazonDmSv20160101BatchStartRecommendations = new(
        "AmazonDMSv20160101.BatchStartRecommendations");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101BatchStartRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101BatchStartRecommendations => onAmazonDmSv20160101BatchStartRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101BatchStartRecommendations, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101BatchStartRecommendations) onAmazonDmSv20160101BatchStartRecommendations();
        else otherwise(Value);
    }
}
