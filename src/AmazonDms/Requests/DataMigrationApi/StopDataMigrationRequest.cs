using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.DataMigrationApi;

/// <summary>
/// The inputs of the StopDataMigration operation.
/// </summary>
public sealed record StopDataMigrationRequest
{
    public required XAmzTargetStopDataMigration XAmzTarget { get; init; }
}
