using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.DataMigrationApi;

/// <summary>
/// The inputs of the CreateDataMigration operation.
/// </summary>
public sealed record CreateDataMigrationRequest
{
    public required XAmzTargetAwsDatabaseMigrationServiceDataMigrationApi XAmzTarget { get; init; }
}
