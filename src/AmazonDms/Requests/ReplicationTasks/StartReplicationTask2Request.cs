using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationTasks;

/// <summary>
/// The inputs of the StartReplicationTask2 operation.
/// </summary>
public sealed record StartReplicationTask2Request
{
    public required XAmzTargetStartReplicationTask XAmzTarget { get; init; }
}
