using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeFleetAdvisorCollectors operation.
/// </summary>
public sealed record DescribeFleetAdvisorCollectorsOperationRequest
{
    public required XAmzTargetDescribeFleetAdvisorCollectors XAmzTarget { get; init; }
}
