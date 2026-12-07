using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeSchemas operation.
/// </summary>
public sealed record DescribeSchemasRequest
{
    public required XAmzTargetDescribeSchemas XAmzTarget { get; init; }
}
