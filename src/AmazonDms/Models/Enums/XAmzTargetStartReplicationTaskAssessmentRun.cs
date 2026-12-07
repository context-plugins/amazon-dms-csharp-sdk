using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartReplicationTaskAssessmentRun>))]
public sealed class XAmzTargetStartReplicationTaskAssessmentRun : OpenStringEnum<XAmzTargetStartReplicationTaskAssessmentRun>
{
    private XAmzTargetStartReplicationTaskAssessmentRun(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartReplicationTaskAssessmentRun AmazonDmSv20160101StartReplicationTaskAssessmentRun = new(
        "AmazonDMSv20160101.StartReplicationTaskAssessmentRun");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartReplicationTaskAssessmentRun,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101StartReplicationTaskAssessmentRun => onAmazonDmSv20160101StartReplicationTaskAssessmentRun(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartReplicationTaskAssessmentRun, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101StartReplicationTaskAssessmentRun) onAmazonDmSv20160101StartReplicationTaskAssessmentRun();
        else otherwise(Value);
    }
}
