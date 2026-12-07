using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the ReloadTables operation.
/// </summary>
public sealed record ReloadTablesRequest
{
    public required XAmzTargetReloadTables XAmzTarget { get; init; }
}
