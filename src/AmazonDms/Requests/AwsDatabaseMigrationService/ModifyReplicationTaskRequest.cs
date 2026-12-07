using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the ModifyReplicationTask operation.
/// </summary>
public sealed record ModifyReplicationTaskRequest
{
    public required XAmzTargetModifyReplicationTask XAmzTarget { get; init; }
}
