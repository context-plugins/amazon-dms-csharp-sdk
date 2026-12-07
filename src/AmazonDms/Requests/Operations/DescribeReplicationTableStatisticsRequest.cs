using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the DescribeReplicationTableStatistics operation.
/// </summary>
public sealed record DescribeReplicationTableStatisticsRequest
{
    public required XAmzTargetDescribeReplicationTableStatistics XAmzTarget { get; init; }
}
