using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeReplicationTaskIndividualAssessments>))]
public sealed class XAmzTargetDescribeReplicationTaskIndividualAssessments : OpenStringEnum<XAmzTargetDescribeReplicationTaskIndividualAssessments>
{
    private XAmzTargetDescribeReplicationTaskIndividualAssessments(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeReplicationTaskIndividualAssessments AmazonDmSv20160101DescribeReplicationTaskIndividualAssessments = new(
        "AmazonDMSv20160101.DescribeReplicationTaskIndividualAssessments");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeReplicationTaskIndividualAssessments,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeReplicationTaskIndividualAssessments => onAmazonDmSv20160101DescribeReplicationTaskIndividualAssessments(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeReplicationTaskIndividualAssessments, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeReplicationTaskIndividualAssessments) onAmazonDmSv20160101DescribeReplicationTaskIndividualAssessments();
        else otherwise(Value);
    }
}
