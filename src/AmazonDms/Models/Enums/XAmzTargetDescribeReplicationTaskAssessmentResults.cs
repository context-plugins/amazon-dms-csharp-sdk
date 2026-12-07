using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeReplicationTaskAssessmentResults>))]
public sealed class XAmzTargetDescribeReplicationTaskAssessmentResults : OpenStringEnum<XAmzTargetDescribeReplicationTaskAssessmentResults>
{
    private XAmzTargetDescribeReplicationTaskAssessmentResults(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeReplicationTaskAssessmentResults AmazonDmSv20160101DescribeReplicationTaskAssessmentResults = new(
        "AmazonDMSv20160101.DescribeReplicationTaskAssessmentResults");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeReplicationTaskAssessmentResults,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeReplicationTaskAssessmentResults => onAmazonDmSv20160101DescribeReplicationTaskAssessmentResults(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeReplicationTaskAssessmentResults, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeReplicationTaskAssessmentResults) onAmazonDmSv20160101DescribeReplicationTaskAssessmentResults();
        else otherwise(Value);
    }
}
