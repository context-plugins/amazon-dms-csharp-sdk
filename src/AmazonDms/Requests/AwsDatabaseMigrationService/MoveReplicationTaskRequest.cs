using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the MoveReplicationTask operation.
/// </summary>
public sealed record MoveReplicationTaskRequest
{
    public required XAmzTargetMoveReplicationTask XAmzTarget { get; init; }
}
