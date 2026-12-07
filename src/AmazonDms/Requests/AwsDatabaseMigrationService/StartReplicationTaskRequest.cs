using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the StartReplicationTask operation.
/// </summary>
public sealed record StartReplicationTaskRequest
{
    public required XAmzTargetStartReplicationTask XAmzTarget { get; init; }
}
