using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.DataProviderApi;

/// <summary>
/// The inputs of the CreateDataProvider operation.
/// </summary>
public sealed record CreateDataProviderRequest
{
    public required XAmzTargetAwsDatabaseMigrationServiceDataProviderApi XAmzTarget { get; init; }
}
