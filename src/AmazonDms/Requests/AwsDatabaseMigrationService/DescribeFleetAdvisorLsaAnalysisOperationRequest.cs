using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeFleetAdvisorLsaAnalysis operation.
/// </summary>
public sealed record DescribeFleetAdvisorLsaAnalysisOperationRequest
{
    public required XAmzTargetDescribeFleetAdvisorLsaAnalysis XAmzTarget { get; init; }
}
