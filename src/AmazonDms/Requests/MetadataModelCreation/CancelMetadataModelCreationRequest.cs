using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MetadataModelCreation;

/// <summary>
/// The inputs of the CancelMetadataModelCreation operation.
/// </summary>
public sealed record CancelMetadataModelCreationRequest
{
    public required XAmzTargetAwsDatabaseMigrationServiceMetadataModelCreationApi XAmzTarget { get; init; }
}
