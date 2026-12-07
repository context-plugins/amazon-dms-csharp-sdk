using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the CreateEndpoint operation.
/// </summary>
public sealed record CreateEndpointRequest
{
    public required XAmzTargetCreateEndpoint XAmzTarget { get; init; }
}
