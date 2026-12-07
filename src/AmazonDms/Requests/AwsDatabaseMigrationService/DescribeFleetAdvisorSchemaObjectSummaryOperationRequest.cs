using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeFleetAdvisorSchemaObjectSummary operation.
/// </summary>
public sealed record DescribeFleetAdvisorSchemaObjectSummaryOperationRequest
{
    public required XAmzTargetDescribeFleetAdvisorSchemaObjectSummary XAmzTarget { get; init; }
}
