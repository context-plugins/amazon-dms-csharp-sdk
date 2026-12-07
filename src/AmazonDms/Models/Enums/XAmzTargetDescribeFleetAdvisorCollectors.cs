using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetAdvisorCollectors>))]
public sealed class XAmzTargetDescribeFleetAdvisorCollectors : OpenStringEnum<XAmzTargetDescribeFleetAdvisorCollectors>
{
    private XAmzTargetDescribeFleetAdvisorCollectors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetAdvisorCollectors AmazonDmSv20160101DescribeFleetAdvisorCollectors = new(
        "AmazonDMSv20160101.DescribeFleetAdvisorCollectors");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeFleetAdvisorCollectors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeFleetAdvisorCollectors => onAmazonDmSv20160101DescribeFleetAdvisorCollectors(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeFleetAdvisorCollectors, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeFleetAdvisorCollectors) onAmazonDmSv20160101DescribeFleetAdvisorCollectors();
        else otherwise(Value);
    }
}
