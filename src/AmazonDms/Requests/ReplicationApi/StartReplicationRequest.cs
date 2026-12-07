using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationApi;

/// <summary>
/// The inputs of the StartReplication operation.
/// </summary>
public sealed record StartReplicationRequest
{
    public required XAmzTargetStartReplication XAmzTarget { get; init; }
}
