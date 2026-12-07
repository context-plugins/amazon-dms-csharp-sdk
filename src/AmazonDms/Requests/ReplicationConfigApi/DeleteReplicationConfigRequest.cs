using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationConfigApi;

/// <summary>
/// The inputs of the DeleteReplicationConfig operation.
/// </summary>
public sealed record DeleteReplicationConfigRequest
{
    public required XAmzTargetDeleteReplicationConfig XAmzTarget { get; init; }
}
