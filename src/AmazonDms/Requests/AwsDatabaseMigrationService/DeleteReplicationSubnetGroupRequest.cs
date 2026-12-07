using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DeleteReplicationSubnetGroup operation.
/// </summary>
public sealed record DeleteReplicationSubnetGroupRequest
{
    public required XAmzTargetDeleteReplicationSubnetGroup XAmzTarget { get; init; }
}
