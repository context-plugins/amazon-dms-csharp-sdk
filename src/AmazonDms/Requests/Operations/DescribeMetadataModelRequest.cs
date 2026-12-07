using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the DescribeMetadataModel operation.
/// </summary>
public sealed record DescribeMetadataModelRequest
{
    public required XAmzTargetDescribeMetadataModel XAmzTarget { get; init; }
}
