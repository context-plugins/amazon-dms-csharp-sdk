using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeReplicationTaskAssessmentRuns operation.
/// </summary>
public sealed record DescribeReplicationTaskAssessmentRunsRequest
{
    public required XAmzTargetDescribeReplicationTaskAssessmentRuns XAmzTarget { get; init; }
}
