using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeOrderableReplicationInstances operation.
/// </summary>
public sealed record DescribeOrderableReplicationInstancesRequest
{
    public required XAmzTargetDescribeOrderableReplicationInstances XAmzTarget { get; init; }
}
