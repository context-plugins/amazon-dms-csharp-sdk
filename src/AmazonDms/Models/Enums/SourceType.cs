using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The type of DMS resource that generates events. Valid values: replication-instance | replication-task
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceType>))]
public sealed class SourceType : OpenStringEnum<SourceType>
{
    private SourceType(string value) : base(value)
    {
    }

    public static readonly SourceType ReplicationInstance = new("replication-instance");

    public TResult Match<TResult>(Func<TResult> onReplicationInstance, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReplicationInstance => onReplicationInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onReplicationInstance, Action<string> otherwise)
    {
        if (this == ReplicationInstance) onReplicationInstance();
        else otherwise(Value);
    }
}
