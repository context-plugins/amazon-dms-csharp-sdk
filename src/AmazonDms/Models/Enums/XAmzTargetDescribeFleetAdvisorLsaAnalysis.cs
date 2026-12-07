using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetAdvisorLsaAnalysis>))]
public sealed class XAmzTargetDescribeFleetAdvisorLsaAnalysis : OpenStringEnum<XAmzTargetDescribeFleetAdvisorLsaAnalysis>
{
    private XAmzTargetDescribeFleetAdvisorLsaAnalysis(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetAdvisorLsaAnalysis AmazonDmSv20160101DescribeFleetAdvisorLsaAnalysis = new(
        "AmazonDMSv20160101.DescribeFleetAdvisorLsaAnalysis");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeFleetAdvisorLsaAnalysis,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeFleetAdvisorLsaAnalysis => onAmazonDmSv20160101DescribeFleetAdvisorLsaAnalysis(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeFleetAdvisorLsaAnalysis, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeFleetAdvisorLsaAnalysis) onAmazonDmSv20160101DescribeFleetAdvisorLsaAnalysis();
        else otherwise(Value);
    }
}
