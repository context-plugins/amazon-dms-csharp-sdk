using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeReplicationTaskAssessmentRuns>))]
public sealed class XAmzTargetDescribeReplicationTaskAssessmentRuns : OpenStringEnum<XAmzTargetDescribeReplicationTaskAssessmentRuns>
{
    private XAmzTargetDescribeReplicationTaskAssessmentRuns(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeReplicationTaskAssessmentRuns AmazonDmSv20160101DescribeReplicationTaskAssessmentRuns = new(
        "AmazonDMSv20160101.DescribeReplicationTaskAssessmentRuns");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeReplicationTaskAssessmentRuns,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeReplicationTaskAssessmentRuns => onAmazonDmSv20160101DescribeReplicationTaskAssessmentRuns(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeReplicationTaskAssessmentRuns, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeReplicationTaskAssessmentRuns) onAmazonDmSv20160101DescribeReplicationTaskAssessmentRuns();
        else otherwise(Value);
    }
}
