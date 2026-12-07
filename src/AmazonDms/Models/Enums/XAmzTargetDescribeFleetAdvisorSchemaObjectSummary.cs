using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFleetAdvisorSchemaObjectSummary>))]
public sealed class XAmzTargetDescribeFleetAdvisorSchemaObjectSummary : OpenStringEnum<XAmzTargetDescribeFleetAdvisorSchemaObjectSummary>
{
    private XAmzTargetDescribeFleetAdvisorSchemaObjectSummary(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFleetAdvisorSchemaObjectSummary AmazonDmSv20160101DescribeFleetAdvisorSchemaObjectSummary = new(
        "AmazonDMSv20160101.DescribeFleetAdvisorSchemaObjectSummary");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeFleetAdvisorSchemaObjectSummary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeFleetAdvisorSchemaObjectSummary => onAmazonDmSv20160101DescribeFleetAdvisorSchemaObjectSummary(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeFleetAdvisorSchemaObjectSummary, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeFleetAdvisorSchemaObjectSummary) onAmazonDmSv20160101DescribeFleetAdvisorSchemaObjectSummary();
        else otherwise(Value);
    }
}
