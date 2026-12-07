using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeEvents operation.
/// </summary>
public sealed record DescribeEventsRequest
{
    public required XAmzTargetDescribeEvents XAmzTarget { get; init; }
}
