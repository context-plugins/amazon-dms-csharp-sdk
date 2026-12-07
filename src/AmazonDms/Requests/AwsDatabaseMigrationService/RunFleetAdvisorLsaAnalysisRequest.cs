using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the RunFleetAdvisorLsaAnalysis operation.
/// </summary>
public sealed record RunFleetAdvisorLsaAnalysisRequest
{
    public required XAmzTargetRunFleetAdvisorLsaAnalysis XAmzTarget { get; init; }
}
