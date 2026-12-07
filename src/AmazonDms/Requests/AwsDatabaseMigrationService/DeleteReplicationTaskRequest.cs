using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DeleteReplicationTask operation.
/// </summary>
public sealed record DeleteReplicationTaskRequest
{
    public required XAmzTargetDeleteReplicationTask XAmzTarget { get; init; }
}
