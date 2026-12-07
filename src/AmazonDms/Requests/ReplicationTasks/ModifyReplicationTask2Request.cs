using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationTasks;

/// <summary>
/// The inputs of the ModifyReplicationTask2 operation.
/// </summary>
public sealed record ModifyReplicationTask2Request
{
    public required XAmzTargetModifyReplicationTask XAmzTarget { get; init; }
}
