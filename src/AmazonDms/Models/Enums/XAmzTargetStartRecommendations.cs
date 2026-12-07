using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartRecommendations>))]
public sealed class XAmzTargetStartRecommendations : OpenStringEnum<XAmzTargetStartRecommendations>
{
    private XAmzTargetStartRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartRecommendations AmazonDmSv20160101StartRecommendations = new(
        "AmazonDMSv20160101.StartRecommendations");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101StartRecommendations => onAmazonDmSv20160101StartRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartRecommendations, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101StartRecommendations) onAmazonDmSv20160101StartRecommendations();
        else otherwise(Value);
    }
}
