using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the CancelReplicationTaskAssessmentRun operation.
/// </summary>
public sealed record CancelReplicationTaskAssessmentRunRequest
{
    public required XAmzTargetCancelReplicationTaskAssessmentRun XAmzTarget { get; init; }
}
