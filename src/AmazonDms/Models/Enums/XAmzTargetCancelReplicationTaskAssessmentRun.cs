using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCancelReplicationTaskAssessmentRun>))]
public sealed class XAmzTargetCancelReplicationTaskAssessmentRun : OpenStringEnum<XAmzTargetCancelReplicationTaskAssessmentRun>
{
    private XAmzTargetCancelReplicationTaskAssessmentRun(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCancelReplicationTaskAssessmentRun AmazonDmSv20160101CancelReplicationTaskAssessmentRun = new(
        "AmazonDMSv20160101.CancelReplicationTaskAssessmentRun");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CancelReplicationTaskAssessmentRun,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101CancelReplicationTaskAssessmentRun => onAmazonDmSv20160101CancelReplicationTaskAssessmentRun(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CancelReplicationTaskAssessmentRun, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101CancelReplicationTaskAssessmentRun) onAmazonDmSv20160101CancelReplicationTaskAssessmentRun();
        else otherwise(Value);
    }
}
