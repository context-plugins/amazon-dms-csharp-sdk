using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteFleetAdvisorCollector>))]
public sealed class XAmzTargetDeleteFleetAdvisorCollector : OpenStringEnum<XAmzTargetDeleteFleetAdvisorCollector>
{
    private XAmzTargetDeleteFleetAdvisorCollector(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteFleetAdvisorCollector AmazonDmSv20160101DeleteFleetAdvisorCollector = new(
        "AmazonDMSv20160101.DeleteFleetAdvisorCollector");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteFleetAdvisorCollector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DeleteFleetAdvisorCollector => onAmazonDmSv20160101DeleteFleetAdvisorCollector(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteFleetAdvisorCollector, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteFleetAdvisorCollector) onAmazonDmSv20160101DeleteFleetAdvisorCollector();
        else otherwise(Value);
    }
}
