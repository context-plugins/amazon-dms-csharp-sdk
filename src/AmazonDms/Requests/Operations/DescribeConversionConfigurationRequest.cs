using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the DescribeConversionConfiguration operation.
/// </summary>
public sealed record DescribeConversionConfigurationRequest
{
    public required XAmzTargetDescribeConversionConfiguration XAmzTarget { get; init; }
}
