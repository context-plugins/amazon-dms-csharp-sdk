using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MigrationProjectApi;

/// <summary>
/// The inputs of the ModifyMigrationProject operation.
/// </summary>
public sealed record ModifyMigrationProjectRequest
{
    public required XAmzTargetModifyMigrationProject XAmzTarget { get; init; }
}
