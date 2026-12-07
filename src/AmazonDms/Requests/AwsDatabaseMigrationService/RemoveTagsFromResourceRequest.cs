using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the RemoveTagsFromResource operation.
/// </summary>
public sealed record RemoveTagsFromResourceRequest
{
    public required XAmzTargetRemoveTagsFromResource XAmzTarget { get; init; }
}
