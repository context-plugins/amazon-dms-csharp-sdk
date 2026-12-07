using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Endpoints;

/// <summary>
/// The inputs of the DeleteEndpoint2 operation.
/// </summary>
public sealed record DeleteEndpoint2Request
{
    public required XAmzTargetDeleteEndpoint XAmzTarget { get; init; }
}
