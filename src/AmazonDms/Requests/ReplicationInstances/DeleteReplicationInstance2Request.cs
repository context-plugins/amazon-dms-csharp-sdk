using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationInstances;

/// <summary>
/// The inputs of the DeleteReplicationInstance2 operation.
/// </summary>
public sealed record DeleteReplicationInstance2Request
{
    public required XAmzTargetDeleteReplicationInstance XAmzTarget { get; init; }
}
