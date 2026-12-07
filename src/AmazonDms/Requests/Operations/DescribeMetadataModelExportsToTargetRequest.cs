using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the DescribeMetadataModelExportsToTarget operation.
/// </summary>
public sealed record DescribeMetadataModelExportsToTargetRequest
{
    public required XAmzTargetDescribeMetadataModelExportsToTarget XAmzTarget { get; init; }
}
