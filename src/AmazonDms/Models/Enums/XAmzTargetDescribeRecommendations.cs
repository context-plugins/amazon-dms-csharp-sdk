using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeRecommendations>))]
public sealed class XAmzTargetDescribeRecommendations : OpenStringEnum<XAmzTargetDescribeRecommendations>
{
    private XAmzTargetDescribeRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeRecommendations AmazonDmSv20160101DescribeRecommendations = new(
        "AmazonDMSv20160101.DescribeRecommendations");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeRecommendations => onAmazonDmSv20160101DescribeRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeRecommendations, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeRecommendations) onAmazonDmSv20160101DescribeRecommendations();
        else otherwise(Value);
    }
}
