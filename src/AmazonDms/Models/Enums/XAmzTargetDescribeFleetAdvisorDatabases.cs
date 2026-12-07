using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetAdvisorDatabases>))]
public sealed class XAmzTargetDescribeFleetAdvisorDatabases : OpenStringEnum<XAmzTargetDescribeFleetAdvisorDatabases>
{
    private XAmzTargetDescribeFleetAdvisorDatabases(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetAdvisorDatabases AmazonDmSv20160101DescribeFleetAdvisorDatabases = new(
        "AmazonDMSv20160101.DescribeFleetAdvisorDatabases");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeFleetAdvisorDatabases,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeFleetAdvisorDatabases => onAmazonDmSv20160101DescribeFleetAdvisorDatabases(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeFleetAdvisorDatabases, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeFleetAdvisorDatabases) onAmazonDmSv20160101DescribeFleetAdvisorDatabases();
        else otherwise(Value);
    }
}
