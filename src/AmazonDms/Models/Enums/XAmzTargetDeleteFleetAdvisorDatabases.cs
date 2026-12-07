using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteFleetAdvisorDatabases>))]
public sealed class XAmzTargetDeleteFleetAdvisorDatabases : OpenStringEnum<XAmzTargetDeleteFleetAdvisorDatabases>
{
    private XAmzTargetDeleteFleetAdvisorDatabases(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteFleetAdvisorDatabases AmazonDmSv20160101DeleteFleetAdvisorDatabases = new(
        "AmazonDMSv20160101.DeleteFleetAdvisorDatabases");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteFleetAdvisorDatabases,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DeleteFleetAdvisorDatabases => onAmazonDmSv20160101DeleteFleetAdvisorDatabases(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteFleetAdvisorDatabases, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteFleetAdvisorDatabases) onAmazonDmSv20160101DeleteFleetAdvisorDatabases();
        else otherwise(Value);
    }
}
