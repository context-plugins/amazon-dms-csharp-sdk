using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeFleetAdvisorSchemas operation.
/// </summary>
public sealed record DescribeFleetAdvisorSchemasOperationRequest
{
    public required XAmzTargetDescribeFleetAdvisorSchemas XAmzTarget { get; init; }
}
