using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MetadataModelCreation;

/// <summary>
/// The inputs of the DescribeMetadataModelCreations operation.
/// </summary>
public sealed record DescribeMetadataModelCreationsRequest
{
    public required XAmzTargetDescribeMetadataModelCreations XAmzTarget { get; init; }
}
