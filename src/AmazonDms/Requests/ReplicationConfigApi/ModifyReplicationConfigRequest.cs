using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationConfigApi;

/// <summary>
/// The inputs of the ModifyReplicationConfig operation.
/// </summary>
public sealed record ModifyReplicationConfigRequest
{
    public required XAmzTargetModifyReplicationConfig XAmzTarget { get; init; }
}
