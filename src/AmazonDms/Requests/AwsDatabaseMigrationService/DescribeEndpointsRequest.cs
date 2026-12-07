using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeEndpoints operation.
/// </summary>
public sealed record DescribeEndpointsRequest
{
    public required XAmzTargetDescribeEndpoints XAmzTarget { get; init; }
}
