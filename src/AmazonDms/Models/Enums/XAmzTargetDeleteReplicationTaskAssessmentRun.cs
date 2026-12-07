using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteReplicationTaskAssessmentRun>))]
public sealed class XAmzTargetDeleteReplicationTaskAssessmentRun : OpenStringEnum<XAmzTargetDeleteReplicationTaskAssessmentRun>
{
    private XAmzTargetDeleteReplicationTaskAssessmentRun(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteReplicationTaskAssessmentRun AmazonDmSv20160101DeleteReplicationTaskAssessmentRun = new(
        "AmazonDMSv20160101.DeleteReplicationTaskAssessmentRun");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteReplicationTaskAssessmentRun,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DeleteReplicationTaskAssessmentRun => onAmazonDmSv20160101DeleteReplicationTaskAssessmentRun(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteReplicationTaskAssessmentRun, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DeleteReplicationTaskAssessmentRun) onAmazonDmSv20160101DeleteReplicationTaskAssessmentRun();
        else otherwise(Value);
    }
}
