using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeFleetAdvisorDatabases operation.
/// </summary>
public sealed record DescribeFleetAdvisorDatabasesOperationRequest
{
    public required XAmzTargetDescribeFleetAdvisorDatabases XAmzTarget { get; init; }
}
