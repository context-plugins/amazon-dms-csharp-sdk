using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeConnections operation.
/// </summary>
public sealed record DescribeConnectionsRequest
{
    public required XAmzTargetDescribeConnections XAmzTarget { get; init; }
}
