using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.ReplicationApi;

/// <summary>
/// The inputs of the DescribeReplications operation.
/// </summary>
public sealed record DescribeReplicationsRequest
{
    public required XAmzTargetAwsDatabaseMigrationServiceReplicationApi XAmzTarget { get; init; }
}
