using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribePendingMaintenanceActions operation.
/// </summary>
public sealed record DescribePendingMaintenanceActionsRequest
{
    public required XAmzTargetDescribePendingMaintenanceActions XAmzTarget { get; init; }
}
