using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartReplicationTaskAssessment>))]
public sealed class XAmzTargetStartReplicationTaskAssessment : OpenStringEnum<XAmzTargetStartReplicationTaskAssessment>
{
    private XAmzTargetStartReplicationTaskAssessment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartReplicationTaskAssessment AmazonDmSv20160101StartReplicationTaskAssessment = new(
        "AmazonDMSv20160101.StartReplicationTaskAssessment");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101StartReplicationTaskAssessment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101StartReplicationTaskAssessment => onAmazonDmSv20160101StartReplicationTaskAssessment(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101StartReplicationTaskAssessment, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101StartReplicationTaskAssessment) onAmazonDmSv20160101StartReplicationTaskAssessment();
        else otherwise(Value);
    }
}
