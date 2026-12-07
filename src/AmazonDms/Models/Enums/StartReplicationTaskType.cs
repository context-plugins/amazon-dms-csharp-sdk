using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The type of replication task to start. start-replication is the only valid action that can be used for the first time a task with the migration type of full-loadfull-load, full-load-and-cdc or cdc is run. Any other action used for the first time on a given task, such as resume-processing and reload-target will result in data errors. You can also use ReloadTables to reload specific tables that failed during migration instead of restarting the task. For a full-load task, the resume-processing option will reload any tables that were partially loaded or not yet loaded during the full load phase. F
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StartReplicationTaskType>))]
public sealed class StartReplicationTaskType : OpenStringEnum<StartReplicationTaskType>
{
    private StartReplicationTaskType(string value) : base(value)
    {
    }

    public static readonly StartReplicationTaskType StartReplication = new("start-replication");

    public static readonly StartReplicationTaskType ResumeProcessing = new("resume-processing");

    public static readonly StartReplicationTaskType ReloadTarget = new("reload-target");

    public TResult Match<TResult>(Func<TResult> onStartReplication,
        Func<TResult> onResumeProcessing,
        Func<TResult> onReloadTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StartReplication => onStartReplication(),
            _ when this == ResumeProcessing => onResumeProcessing(),
            _ when this == ReloadTarget => onReloadTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onStartReplication,
        Action onResumeProcessing,
        Action onReloadTarget,
        Action<string> otherwise)
    {
        if (this == StartReplication) onStartReplication();
        else if (this == ResumeProcessing) onResumeProcessing();
        else if (this == ReloadTarget) onReloadTarget();
        else otherwise(Value);
    }
}
