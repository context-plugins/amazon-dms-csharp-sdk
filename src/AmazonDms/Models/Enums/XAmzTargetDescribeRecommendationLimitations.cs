using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeRecommendationLimitations>))]
public sealed class XAmzTargetDescribeRecommendationLimitations : OpenStringEnum<XAmzTargetDescribeRecommendationLimitations>
{
    private XAmzTargetDescribeRecommendationLimitations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeRecommendationLimitations AmazonDmSv20160101DescribeRecommendationLimitations = new(
        "AmazonDMSv20160101.DescribeRecommendationLimitations");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeRecommendationLimitations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeRecommendationLimitations => onAmazonDmSv20160101DescribeRecommendationLimitations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeRecommendationLimitations, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeRecommendationLimitations) onAmazonDmSv20160101DescribeRecommendationLimitations();
        else otherwise(Value);
    }
}
