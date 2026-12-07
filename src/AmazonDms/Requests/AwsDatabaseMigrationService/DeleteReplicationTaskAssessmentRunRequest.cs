using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DeleteReplicationTaskAssessmentRun operation.
/// </summary>
public sealed record DeleteReplicationTaskAssessmentRunRequest
{
    public required XAmzTargetDeleteReplicationTaskAssessmentRun XAmzTarget { get; init; }
}
