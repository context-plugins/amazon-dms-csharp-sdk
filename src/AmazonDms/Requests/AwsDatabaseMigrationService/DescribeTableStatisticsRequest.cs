using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeTableStatistics operation.
/// </summary>
public sealed record DescribeTableStatisticsRequest
{
    public required XAmzTargetDescribeTableStatistics XAmzTarget { get; init; }
}
