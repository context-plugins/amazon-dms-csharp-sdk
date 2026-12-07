using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeRecommendationLimitations operation.
/// </summary>
public sealed record DescribeRecommendationLimitationsOperationRequest
{
    public required XAmzTargetDescribeRecommendationLimitations XAmzTarget { get; init; }
}
