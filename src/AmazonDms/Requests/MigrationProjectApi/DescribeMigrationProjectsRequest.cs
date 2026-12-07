using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MigrationProjectApi;

/// <summary>
/// The inputs of the DescribeMigrationProjects operation.
/// </summary>
public sealed record DescribeMigrationProjectsRequest
{
    public required XAmzTargetDescribeMigrationProjects XAmzTarget { get; init; }
}
