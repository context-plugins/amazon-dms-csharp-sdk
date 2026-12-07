using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.DataMigrationApi;

/// <summary>
/// The inputs of the ModifyDataMigration operation.
/// </summary>
public sealed record ModifyDataMigrationRequest
{
    public required XAmzTargetModifyDataMigration XAmzTarget { get; init; }
}
