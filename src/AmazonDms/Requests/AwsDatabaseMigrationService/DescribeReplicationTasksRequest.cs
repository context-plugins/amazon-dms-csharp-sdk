using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeReplicationTasks operation.
/// </summary>
public sealed record DescribeReplicationTasksRequest
{
    public required XAmzTargetDescribeReplicationTasks XAmzTarget { get; init; }
}
