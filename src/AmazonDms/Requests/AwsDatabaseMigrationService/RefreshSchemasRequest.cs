using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the RefreshSchemas operation.
/// </summary>
public sealed record RefreshSchemasRequest
{
    public required XAmzTargetRefreshSchemas XAmzTarget { get; init; }
}
