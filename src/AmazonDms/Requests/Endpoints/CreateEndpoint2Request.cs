using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Endpoints;

/// <summary>
/// The inputs of the CreateEndpoint2 operation.
/// </summary>
public sealed record CreateEndpoint2Request
{
    public required XAmzTargetCreateEndpoint XAmzTarget { get; init; }
}
