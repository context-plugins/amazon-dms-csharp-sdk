using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the BatchStartRecommendations operation.
/// </summary>
public sealed record BatchStartRecommendationsOperationRequest
{
    public required XAmzTargetBatchStartRecommendations XAmzTarget { get; init; }
}
