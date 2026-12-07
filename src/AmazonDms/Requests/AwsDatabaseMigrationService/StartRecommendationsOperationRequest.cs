using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the StartRecommendations operation.
/// </summary>
public sealed record StartRecommendationsOperationRequest
{
    public required XAmzTargetStartRecommendations XAmzTarget { get; init; }
}
