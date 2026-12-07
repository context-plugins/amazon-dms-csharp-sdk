using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationInstances;

/// <summary>
/// The inputs of the ModifyReplicationInstance2 operation.
/// </summary>
public sealed record ModifyReplicationInstance2Request
{
    public required XAmzTargetModifyReplicationInstance XAmzTarget { get; init; }
}
