using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeEventCategories operation.
/// </summary>
public sealed record DescribeEventCategoriesRequest
{
    public required XAmzTargetDescribeEventCategories XAmzTarget { get; init; }
}
