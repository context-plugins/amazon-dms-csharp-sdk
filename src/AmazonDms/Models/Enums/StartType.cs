using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Specifies the start type for the data migration. Valid values include start-replication, reload-target, and resume-processing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StartType>))]
public sealed class StartType : OpenStringEnum<StartType>
{
    private StartType(string value) : base(value)
    {
    }

    public static readonly StartType ReloadTarget = new("reload-target");

    public static readonly StartType ResumeProcessing = new("resume-processing");

    public static readonly StartType StartReplication = new("start-replication");

    public TResult Match<TResult>(Func<TResult> onReloadTarget,
        Func<TResult> onResumeProcessing,
        Func<TResult> onStartReplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReloadTarget => onReloadTarget(),
            _ when this == ResumeProcessing => onResumeProcessing(),
            _ when this == StartReplication => onStartReplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onReloadTarget,
        Action onResumeProcessing,
        Action onStartReplication,
        Action<string> otherwise)
    {
        if (this == ReloadTarget) onReloadTarget();
        else if (this == ResumeProcessing) onResumeProcessing();
        else if (this == StartReplication) onStartReplication();
        else otherwise(Value);
    }
}
