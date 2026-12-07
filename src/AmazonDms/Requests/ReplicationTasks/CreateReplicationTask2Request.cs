using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationTasks;

/// <summary>
/// The inputs of the CreateReplicationTask2 operation.
/// </summary>
public sealed record CreateReplicationTask2Request
{
    public required XAmzTargetCreateReplicationTask XAmzTarget { get; init; }
}
