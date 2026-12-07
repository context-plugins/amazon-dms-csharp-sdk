using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeReplicationInstances operation.
/// </summary>
public sealed record DescribeReplicationInstancesRequest
{
    public required XAmzTargetDescribeReplicationInstances XAmzTarget { get; init; }
}
