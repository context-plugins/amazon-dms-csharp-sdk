using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the DescribeMetadataModelImports operation.
/// </summary>
public sealed record DescribeMetadataModelImportsRequest
{
    public required XAmzTargetDescribeMetadataModelImports XAmzTarget { get; init; }
}
