using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MetadataModelCreation;

/// <summary>
/// The inputs of the StartMetadataModelCreation operation.
/// </summary>
public sealed record StartMetadataModelCreationRequest
{
    public required XAmzTargetStartMetadataModelCreation XAmzTarget { get; init; }
}
