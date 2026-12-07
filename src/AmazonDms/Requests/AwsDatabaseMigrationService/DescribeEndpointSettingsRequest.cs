using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeEndpointSettings operation.
/// </summary>
public sealed record DescribeEndpointSettingsRequest
{
    public required XAmzTargetDescribeEndpointSettings XAmzTarget { get; init; }
}
