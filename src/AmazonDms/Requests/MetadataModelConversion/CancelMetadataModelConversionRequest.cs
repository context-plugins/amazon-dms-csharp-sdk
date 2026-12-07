using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MetadataModelConversion;

/// <summary>
/// The inputs of the CancelMetadataModelConversion operation.
/// </summary>
public sealed record CancelMetadataModelConversionRequest
{
    public required XAmzTargetAwsDatabaseMigrationServiceMetadataModelConversionApi XAmzTarget { get; init; }
}
