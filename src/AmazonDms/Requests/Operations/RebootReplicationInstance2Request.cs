using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the RebootReplicationInstance2 operation.
/// </summary>
public sealed record RebootReplicationInstance2Request
{
    public required XAmzTargetRebootReplicationInstance XAmzTarget { get; init; }
}
