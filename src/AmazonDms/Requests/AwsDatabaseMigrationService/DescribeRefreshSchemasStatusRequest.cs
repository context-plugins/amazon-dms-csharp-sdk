using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeRefreshSchemasStatus operation.
/// </summary>
public sealed record DescribeRefreshSchemasStatusRequest
{
    public required XAmzTargetDescribeRefreshSchemasStatus XAmzTarget { get; init; }
}
