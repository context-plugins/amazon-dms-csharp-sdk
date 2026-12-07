using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the StartMetadataModelExportAsScript operation.
/// </summary>
public sealed record StartMetadataModelExportAsScriptRequest
{
    public required XAmzTargetStartMetadataModelExportAsScript XAmzTarget { get; init; }
}
