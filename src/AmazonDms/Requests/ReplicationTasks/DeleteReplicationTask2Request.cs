using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationTasks;

/// <summary>
/// The inputs of the DeleteReplicationTask2 operation.
/// </summary>
public sealed record DeleteReplicationTask2Request
{
    public required XAmzTargetDeleteReplicationTask XAmzTarget { get; init; }
}
