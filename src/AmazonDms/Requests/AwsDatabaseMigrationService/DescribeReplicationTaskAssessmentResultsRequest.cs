using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeReplicationTaskAssessmentResults operation.
/// </summary>
public sealed record DescribeReplicationTaskAssessmentResultsRequest
{
    public required XAmzTargetDescribeReplicationTaskAssessmentResults XAmzTarget { get; init; }
}
