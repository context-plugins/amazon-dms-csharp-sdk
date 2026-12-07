using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.InstanceProfileApi;

/// <summary>
/// The inputs of the DescribeInstanceProfiles operation.
/// </summary>
public sealed record DescribeInstanceProfilesRequest
{
    public required XAmzTargetDescribeInstanceProfiles XAmzTarget { get; init; }
}
