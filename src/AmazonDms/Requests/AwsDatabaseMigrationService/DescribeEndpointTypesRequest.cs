using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeEndpointTypes operation.
/// </summary>
public sealed record DescribeEndpointTypesRequest
{
    public required XAmzTargetDescribeEndpointTypes XAmzTarget { get; init; }
}
