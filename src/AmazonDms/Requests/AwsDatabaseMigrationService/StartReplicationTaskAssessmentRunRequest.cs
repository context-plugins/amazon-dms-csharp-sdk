using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the StartReplicationTaskAssessmentRun operation.
/// </summary>
public sealed record StartReplicationTaskAssessmentRunRequest
{
    public required XAmzTargetStartReplicationTaskAssessmentRun XAmzTarget { get; init; }
}
