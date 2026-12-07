using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the RefreshSchemas2 operation.
/// </summary>
public sealed record RefreshSchemas2Request
{
    public required XAmzTargetRefreshSchemas XAmzTarget { get; init; }
}
