using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationApi;

/// <summary>
/// The inputs of the StopReplication operation.
/// </summary>
public sealed record StopReplicationRequest
{
    public required XAmzTargetStopReplication XAmzTarget { get; init; }
}
