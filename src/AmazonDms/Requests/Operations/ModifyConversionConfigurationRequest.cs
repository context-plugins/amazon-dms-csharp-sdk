using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the ModifyConversionConfiguration operation.
/// </summary>
public sealed record ModifyConversionConfigurationRequest
{
    public required XAmzTargetModifyConversionConfiguration XAmzTarget { get; init; }
}
