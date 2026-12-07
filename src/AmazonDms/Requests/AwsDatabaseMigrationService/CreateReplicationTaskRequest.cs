using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the CreateReplicationTask operation.
/// </summary>
public sealed record CreateReplicationTaskRequest
{
    public required XAmzTargetCreateReplicationTask XAmzTarget { get; init; }
}
