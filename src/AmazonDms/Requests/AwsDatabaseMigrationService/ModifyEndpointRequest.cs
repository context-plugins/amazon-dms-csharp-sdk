using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the ModifyEndpoint operation.
/// </summary>
public sealed record ModifyEndpointRequest
{
    public required XAmzTargetModifyEndpoint XAmzTarget { get; init; }
}
