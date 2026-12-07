using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationConfigApi;

/// <summary>
/// The inputs of the CreateReplicationConfig operation.
/// </summary>
public sealed record CreateReplicationConfigRequest
{
    public required XAmzTargetAwsDatabaseMigrationServiceReplicationConfigApi XAmzTarget { get; init; }
}
