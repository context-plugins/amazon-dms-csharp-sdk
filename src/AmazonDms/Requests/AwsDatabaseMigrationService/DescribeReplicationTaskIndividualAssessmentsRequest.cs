using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeReplicationTaskIndividualAssessments operation.
/// </summary>
public sealed record DescribeReplicationTaskIndividualAssessmentsRequest
{
    public required XAmzTargetDescribeReplicationTaskIndividualAssessments XAmzTarget { get; init; }
}
