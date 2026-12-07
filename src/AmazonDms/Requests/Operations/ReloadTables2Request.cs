using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the ReloadTables2 operation.
/// </summary>
public sealed record ReloadTables2Request
{
    public required XAmzTargetReloadTables XAmzTarget { get; init; }
}
