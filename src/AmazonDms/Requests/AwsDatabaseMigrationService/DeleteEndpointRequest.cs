using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DeleteEndpoint operation.
/// </summary>
public sealed record DeleteEndpointRequest
{
    public required XAmzTargetDeleteEndpoint XAmzTarget { get; init; }
}
