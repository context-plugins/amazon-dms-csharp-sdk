using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the DescribeEngineVersions operation.
/// </summary>
public sealed record DescribeEngineVersionsRequest
{
    public required XAmzTargetDescribeEngineVersions XAmzTarget { get; init; }
}
