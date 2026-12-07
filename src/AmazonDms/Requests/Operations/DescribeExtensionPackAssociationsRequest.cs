using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the DescribeExtensionPackAssociations operation.
/// </summary>
public sealed record DescribeExtensionPackAssociationsRequest
{
    public required XAmzTargetDescribeExtensionPackAssociations XAmzTarget { get; init; }
}
