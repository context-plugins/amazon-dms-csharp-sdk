using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationInstances;

/// <summary>
/// The inputs of the CreateReplicationInstance2 operation.
/// </summary>
public sealed record CreateReplicationInstance2Request
{
    public required XAmzTargetCreateReplicationInstance XAmzTarget { get; init; }
}
