using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.DataProviderApi;

/// <summary>
/// The inputs of the DeleteDataProvider operation.
/// </summary>
public sealed record DeleteDataProviderRequest
{
    public required XAmzTargetDeleteDataProvider XAmzTarget { get; init; }
}
