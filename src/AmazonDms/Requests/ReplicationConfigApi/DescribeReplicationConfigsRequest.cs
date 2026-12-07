using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationConfigApi;

/// <summary>
/// The inputs of the DescribeReplicationConfigs operation.
/// </summary>
public sealed record DescribeReplicationConfigsRequest
{
    public required XAmzTargetDescribeReplicationConfigs XAmzTarget { get; init; }
}
