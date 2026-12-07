using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the CreateEventSubscription operation.
/// </summary>
public sealed record CreateEventSubscriptionRequest
{
    public required XAmzTargetCreateEventSubscription XAmzTarget { get; init; }
}
