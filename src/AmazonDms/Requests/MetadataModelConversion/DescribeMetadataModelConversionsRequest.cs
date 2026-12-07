using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.MetadataModelConversion;

/// <summary>
/// The inputs of the DescribeMetadataModelConversions operation.
/// </summary>
public sealed record DescribeMetadataModelConversionsRequest
{
    public required XAmzTargetDescribeMetadataModelConversions XAmzTarget { get; init; }
}
