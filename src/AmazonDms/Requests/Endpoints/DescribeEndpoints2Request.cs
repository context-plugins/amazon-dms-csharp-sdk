using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Endpoints;

/// <summary>
/// The inputs of the DescribeEndpoints2 operation.
/// </summary>
public sealed record DescribeEndpoints2Request
{
    public required XAmzTargetDescribeEndpoints XAmzTarget { get; init; }
}
