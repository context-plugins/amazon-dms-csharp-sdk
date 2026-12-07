using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MigrationProjectApi;

/// <summary>
/// The inputs of the DeleteMigrationProject operation.
/// </summary>
public sealed record DeleteMigrationProjectRequest
{
    public required XAmzTargetDeleteMigrationProject XAmzTarget { get; init; }
}
