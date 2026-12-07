using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the DescribeMetadataModelExportsAsScript operation.
/// </summary>
public sealed record DescribeMetadataModelExportsAsScriptRequest
{
    public required XAmzTargetDescribeMetadataModelExportsAsScript XAmzTarget { get; init; }
}
