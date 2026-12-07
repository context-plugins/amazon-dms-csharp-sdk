using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DeleteFleetAdvisorDatabases operation.
/// </summary>
public sealed record DeleteFleetAdvisorDatabasesOperationRequest
{
    public required XAmzTargetDeleteFleetAdvisorDatabases XAmzTarget { get; init; }
}
