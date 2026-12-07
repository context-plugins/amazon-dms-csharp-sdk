using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.InstanceProfileApi;

/// <summary>
/// The inputs of the DeleteInstanceProfile operation.
/// </summary>
public sealed record DeleteInstanceProfileRequest
{
    public required XAmzTargetDeleteInstanceProfile XAmzTarget { get; init; }
}
