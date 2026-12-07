using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeEventSubscriptions operation.
/// </summary>
public sealed record DescribeEventSubscriptionsRequest
{
    public required XAmzTargetDescribeEventSubscriptions XAmzTarget { get; init; }
}
