using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeApplicableIndividualAssessments operation.
/// </summary>
public sealed record DescribeApplicableIndividualAssessmentsRequest
{
    public required XAmzTargetDescribeApplicableIndividualAssessments XAmzTarget { get; init; }
}
