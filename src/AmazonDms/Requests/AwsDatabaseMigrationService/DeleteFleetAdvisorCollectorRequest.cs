using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DeleteFleetAdvisorCollector operation.
/// </summary>
public sealed record DeleteFleetAdvisorCollectorRequest
{
    public required XAmzTargetDeleteFleetAdvisorCollector XAmzTarget { get; init; }
}
