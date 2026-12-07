using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeAccountAttributes operation.
/// </summary>
public sealed record DescribeAccountAttributesRequest
{
    public required XAmzTargetDescribeAccountAttributes XAmzTarget { get; init; }
}
