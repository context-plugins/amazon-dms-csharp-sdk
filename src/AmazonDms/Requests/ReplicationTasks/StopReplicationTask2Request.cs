using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationTasks;

/// <summary>
/// The inputs of the StopReplicationTask2 operation.
/// </summary>
public sealed record StopReplicationTask2Request
{
    public required XAmzTargetStopReplicationTask XAmzTarget { get; init; }
}
