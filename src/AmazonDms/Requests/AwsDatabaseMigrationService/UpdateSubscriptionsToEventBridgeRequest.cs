using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the UpdateSubscriptionsToEventBridge operation.
/// </summary>
public sealed record UpdateSubscriptionsToEventBridgeRequest
{
    public required XAmzTargetUpdateSubscriptionsToEventBridge XAmzTarget { get; init; }
}
