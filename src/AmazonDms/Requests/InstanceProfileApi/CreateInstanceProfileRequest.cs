using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.InstanceProfileApi;

/// <summary>
/// The inputs of the CreateInstanceProfile operation.
/// </summary>
public sealed record CreateInstanceProfileRequest
{
    public required XAmzTargetAwsDatabaseMigrationServiceInstanceProfileApi XAmzTarget { get; init; }
}
