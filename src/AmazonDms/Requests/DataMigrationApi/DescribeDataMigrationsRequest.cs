using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.DataMigrationApi;

/// <summary>
/// The inputs of the DescribeDataMigrations operation.
/// </summary>
public sealed record DescribeDataMigrationsRequest
{
    public required XAmzTargetDescribeDataMigrations XAmzTarget { get; init; }
}
