using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the ModifyEventSubscription operation.
/// </summary>
public sealed record ModifyEventSubscriptionRequest
{
    public required XAmzTargetModifyEventSubscription XAmzTarget { get; init; }
}
