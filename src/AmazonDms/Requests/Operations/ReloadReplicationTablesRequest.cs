using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the ReloadReplicationTables operation.
/// </summary>
public sealed record ReloadReplicationTablesRequest
{
    public required XAmzTargetReloadReplicationTables XAmzTarget { get; init; }
}
