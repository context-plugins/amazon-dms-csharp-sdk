using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.DataProviderApi;

/// <summary>
/// The inputs of the ModifyDataProvider operation.
/// </summary>
public sealed record ModifyDataProviderRequest
{
    public required XAmzTargetModifyDataProvider XAmzTarget { get; init; }
}
