using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the StartMetadataModelExportToTarget operation.
/// </summary>
public sealed record StartMetadataModelExportToTargetRequest
{
    public required XAmzTargetStartMetadataModelExportToTarget XAmzTarget { get; init; }
}
