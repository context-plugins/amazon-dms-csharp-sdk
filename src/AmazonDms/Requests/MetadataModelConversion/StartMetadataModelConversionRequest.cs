using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MetadataModelConversion;

/// <summary>
/// The inputs of the StartMetadataModelConversion operation.
/// </summary>
public sealed record StartMetadataModelConversionRequest
{
    public required XAmzTargetStartMetadataModelConversion XAmzTarget { get; init; }
}
