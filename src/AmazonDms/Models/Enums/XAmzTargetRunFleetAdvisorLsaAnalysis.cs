using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRunFleetAdvisorLsaAnalysis>))]
public sealed class XAmzTargetRunFleetAdvisorLsaAnalysis : OpenStringEnum<XAmzTargetRunFleetAdvisorLsaAnalysis>
{
    private XAmzTargetRunFleetAdvisorLsaAnalysis(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRunFleetAdvisorLsaAnalysis AmazonDmSv20160101RunFleetAdvisorLsaAnalysis = new(
        "AmazonDMSv20160101.RunFleetAdvisorLsaAnalysis");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101RunFleetAdvisorLsaAnalysis,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101RunFleetAdvisorLsaAnalysis => onAmazonDmSv20160101RunFleetAdvisorLsaAnalysis(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101RunFleetAdvisorLsaAnalysis, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101RunFleetAdvisorLsaAnalysis) onAmazonDmSv20160101RunFleetAdvisorLsaAnalysis();
        else otherwise(Value);
    }
}
