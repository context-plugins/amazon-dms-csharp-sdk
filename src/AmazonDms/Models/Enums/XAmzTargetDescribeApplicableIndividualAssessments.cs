using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeApplicableIndividualAssessments>))]
public sealed class XAmzTargetDescribeApplicableIndividualAssessments : OpenStringEnum<XAmzTargetDescribeApplicableIndividualAssessments>
{
    private XAmzTargetDescribeApplicableIndividualAssessments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeApplicableIndividualAssessments AmazonDmSv20160101DescribeApplicableIndividualAssessments = new(
        "AmazonDMSv20160101.DescribeApplicableIndividualAssessments");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeApplicableIndividualAssessments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeApplicableIndividualAssessments => onAmazonDmSv20160101DescribeApplicableIndividualAssessments(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeApplicableIndividualAssessments, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeApplicableIndividualAssessments) onAmazonDmSv20160101DescribeApplicableIndividualAssessments();
        else otherwise(Value);
    }
}
