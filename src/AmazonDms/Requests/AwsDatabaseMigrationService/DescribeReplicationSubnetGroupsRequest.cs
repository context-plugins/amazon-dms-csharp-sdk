using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeReplicationSubnetGroups operation.
/// </summary>
public sealed record DescribeReplicationSubnetGroupsRequest
{
    public required XAmzTargetDescribeReplicationSubnetGroups XAmzTarget { get; init; }
}
