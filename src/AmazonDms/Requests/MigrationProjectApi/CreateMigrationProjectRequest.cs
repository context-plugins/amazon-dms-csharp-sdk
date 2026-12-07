using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MigrationProjectApi;

/// <summary>
/// The inputs of the CreateMigrationProject operation.
/// </summary>
public sealed record CreateMigrationProjectRequest
{
    public required XAmzTargetAwsDatabaseMigrationServiceMigrationProjectApi XAmzTarget { get; init; }
}
