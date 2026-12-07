using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.DataProviderApi;

/// <summary>
/// The inputs of the DescribeDataProviders operation.
/// </summary>
public sealed record DescribeDataProvidersRequest
{
    public required XAmzTargetDescribeDataProviders XAmzTarget { get; init; }
}
