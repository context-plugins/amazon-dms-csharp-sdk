using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the CreateReplicationSubnetGroup operation.
/// </summary>
public sealed record CreateReplicationSubnetGroupRequest
{
    public required XAmzTargetCreateReplicationSubnetGroup XAmzTarget { get; init; }
}
