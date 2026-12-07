using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DeleteReplicationInstance operation.
/// </summary>
public sealed record DeleteReplicationInstanceRequest
{
    public required XAmzTargetDeleteReplicationInstance XAmzTarget { get; init; }
}
