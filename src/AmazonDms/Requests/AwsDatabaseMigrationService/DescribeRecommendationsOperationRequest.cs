using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeRecommendations operation.
/// </summary>
public sealed record DescribeRecommendationsOperationRequest
{
    public required XAmzTargetDescribeRecommendations XAmzTarget { get; init; }
}
