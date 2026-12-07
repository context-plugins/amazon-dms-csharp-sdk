using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationInstances;

/// <summary>
/// The inputs of the DescribeReplicationInstances2 operation.
/// </summary>
public sealed record DescribeReplicationInstances2Request
{
    public required XAmzTargetDescribeReplicationInstances XAmzTarget { get; init; }
}
