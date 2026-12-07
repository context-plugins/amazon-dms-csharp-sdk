using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MetadataModelAssessment;

/// <summary>
/// The inputs of the DescribeMetadataModelAssessments operation.
/// </summary>
public sealed record DescribeMetadataModelAssessmentsRequest
{
    public required XAmzTargetAwsDatabaseMigrationServiceMetadataModelAssessmentApi XAmzTarget { get; init; }
}
