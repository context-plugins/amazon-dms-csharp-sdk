using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.DataMigrationApi;

/// <summary>
/// The inputs of the DeleteDataMigration operation.
/// </summary>
public sealed record DeleteDataMigrationRequest
{
    public required XAmzTargetDeleteDataMigration XAmzTarget { get; init; }
}
