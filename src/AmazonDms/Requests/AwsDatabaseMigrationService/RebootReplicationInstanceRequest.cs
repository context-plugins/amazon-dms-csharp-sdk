using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the RebootReplicationInstance operation.
/// </summary>
public sealed record RebootReplicationInstanceRequest
{
    public required XAmzTargetRebootReplicationInstance XAmzTarget { get; init; }
}
