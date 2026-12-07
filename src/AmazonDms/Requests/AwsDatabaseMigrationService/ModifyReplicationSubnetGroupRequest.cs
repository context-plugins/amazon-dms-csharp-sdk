using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the ModifyReplicationSubnetGroup operation.
/// </summary>
public sealed record ModifyReplicationSubnetGroupRequest
{
    public required XAmzTargetModifyReplicationSubnetGroup XAmzTarget { get; init; }
}
