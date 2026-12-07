using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the CreateFleetAdvisorCollector operation.
/// </summary>
public sealed record CreateFleetAdvisorCollectorOperationRequest
{
    public required XAmzTargetCreateFleetAdvisorCollector XAmzTarget { get; init; }
}
