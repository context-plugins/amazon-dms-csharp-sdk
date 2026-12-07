using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the DescribeMetadataModelChildren operation.
/// </summary>
public sealed record DescribeMetadataModelChildrenRequest
{
    public required XAmzTargetDescribeMetadataModelChildren XAmzTarget { get; init; }
}
