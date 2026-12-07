using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the StartReplicationTaskAssessment operation.
/// </summary>
public sealed record StartReplicationTaskAssessmentRequest
{
    public required XAmzTargetStartReplicationTaskAssessment XAmzTarget { get; init; }
}
