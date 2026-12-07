using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DeleteEventSubscription operation.
/// </summary>
public sealed record DeleteEventSubscriptionRequest
{
    public required XAmzTargetDeleteEventSubscription XAmzTarget { get; init; }
}
