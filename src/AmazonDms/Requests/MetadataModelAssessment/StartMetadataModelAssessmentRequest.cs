using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MetadataModelAssessment;

/// <summary>
/// The inputs of the StartMetadataModelAssessment operation.
/// </summary>
public sealed record StartMetadataModelAssessmentRequest
{
    public required XAmzTargetStartMetadataModelAssessment XAmzTarget { get; init; }
}
