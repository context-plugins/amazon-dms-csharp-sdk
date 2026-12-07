using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateFleetAdvisorCollector>))]
public sealed class XAmzTargetCreateFleetAdvisorCollector : OpenStringEnum<XAmzTargetCreateFleetAdvisorCollector>
{
    private XAmzTargetCreateFleetAdvisorCollector(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateFleetAdvisorCollector AmazonDmSv20160101CreateFleetAdvisorCollector = new(
        "AmazonDMSv20160101.CreateFleetAdvisorCollector");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CreateFleetAdvisorCollector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101CreateFleetAdvisorCollector => onAmazonDmSv20160101CreateFleetAdvisorCollector(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CreateFleetAdvisorCollector, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101CreateFleetAdvisorCollector) onAmazonDmSv20160101CreateFleetAdvisorCollector();
        else otherwise(Value);
    }
}
