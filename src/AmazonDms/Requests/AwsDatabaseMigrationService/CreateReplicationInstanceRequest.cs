using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the CreateReplicationInstance operation.
/// </summary>
public sealed record CreateReplicationInstanceRequest
{
    public required XAmzTargetCreateReplicationInstance XAmzTarget { get; init; }
}
