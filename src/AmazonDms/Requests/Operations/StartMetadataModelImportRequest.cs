using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the StartMetadataModelImport operation.
/// </summary>
public sealed record StartMetadataModelImportRequest
{
    public required XAmzTargetStartMetadataModelImport XAmzTarget { get; init; }
}
