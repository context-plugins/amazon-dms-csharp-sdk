using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the MoveReplicationTask2 operation.
/// </summary>
public sealed record MoveReplicationTask2Request
{
    public required XAmzTargetMoveReplicationTask XAmzTarget { get; init; }
}
