using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeReplicationInstanceTaskLogs operation.
/// </summary>
public sealed record DescribeReplicationInstanceTaskLogsRequest
{
    public required XAmzTargetDescribeReplicationInstanceTaskLogs XAmzTarget { get; init; }
}
