using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the StopReplicationTask operation.
/// </summary>
public sealed record StopReplicationTaskRequest
{
    public required XAmzTargetStopReplicationTask XAmzTarget { get; init; }
}
