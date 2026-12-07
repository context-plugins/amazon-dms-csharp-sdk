using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the ApplyPendingMaintenanceAction operation.
/// </summary>
public sealed record ApplyPendingMaintenanceActionRequest
{
    public required XAmzTargetApplyPendingMaintenanceAction XAmzTarget { get; init; }
}
