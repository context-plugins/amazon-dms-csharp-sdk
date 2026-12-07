using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetAdvisorSchemas>))]
public sealed class XAmzTargetDescribeFleetAdvisorSchemas : OpenStringEnum<XAmzTargetDescribeFleetAdvisorSchemas>
{
    private XAmzTargetDescribeFleetAdvisorSchemas(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetAdvisorSchemas AmazonDmSv20160101DescribeFleetAdvisorSchemas = new(
        "AmazonDMSv20160101.DescribeFleetAdvisorSchemas");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeFleetAdvisorSchemas,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeFleetAdvisorSchemas => onAmazonDmSv20160101DescribeFleetAdvisorSchemas(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeFleetAdvisorSchemas, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeFleetAdvisorSchemas) onAmazonDmSv20160101DescribeFleetAdvisorSchemas();
        else otherwise(Value);
    }
}
