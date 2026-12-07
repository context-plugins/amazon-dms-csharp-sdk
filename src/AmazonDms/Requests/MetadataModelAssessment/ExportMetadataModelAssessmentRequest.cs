using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MetadataModelAssessment;

/// <summary>
/// The inputs of the ExportMetadataModelAssessment operation.
/// </summary>
public sealed record ExportMetadataModelAssessmentRequest
{
    public required XAmzTargetExportMetadataModelAssessment XAmzTarget { get; init; }
}
