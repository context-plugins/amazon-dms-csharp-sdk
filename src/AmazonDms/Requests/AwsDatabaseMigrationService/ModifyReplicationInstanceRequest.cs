using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the ModifyReplicationInstance operation.
/// </summary>
public sealed record ModifyReplicationInstanceRequest
{
    public required XAmzTargetModifyReplicationInstance XAmzTarget { get; init; }
}
