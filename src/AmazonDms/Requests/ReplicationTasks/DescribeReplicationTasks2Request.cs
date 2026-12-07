using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationTasks;

/// <summary>
/// The inputs of the DescribeReplicationTasks2 operation.
/// </summary>
public sealed record DescribeReplicationTasks2Request
{
    public required XAmzTargetDescribeReplicationTasks XAmzTarget { get; init; }
}
