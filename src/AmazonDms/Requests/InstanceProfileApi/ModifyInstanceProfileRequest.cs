using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.InstanceProfileApi;

/// <summary>
/// The inputs of the ModifyInstanceProfile operation.
/// </summary>
public sealed record ModifyInstanceProfileRequest
{
    public required XAmzTargetModifyInstanceProfile XAmzTarget { get; init; }
}
