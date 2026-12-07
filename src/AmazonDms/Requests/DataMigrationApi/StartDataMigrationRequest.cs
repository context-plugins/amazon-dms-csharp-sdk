using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.DataMigrationApi;

/// <summary>
/// The inputs of the StartDataMigration operation.
/// </summary>
public sealed record StartDataMigrationRequest
{
    public required XAmzTargetStartDataMigration XAmzTarget { get; init; }
}
