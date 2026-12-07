using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Endpoints;

/// <summary>
/// The inputs of the ModifyEndpoint2 operation.
/// </summary>
public sealed record ModifyEndpoint2Request
{
    public required XAmzTargetModifyEndpoint XAmzTarget { get; init; }
}
