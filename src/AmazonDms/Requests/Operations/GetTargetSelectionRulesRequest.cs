using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the GetTargetSelectionRules operation.
/// </summary>
public sealed record GetTargetSelectionRulesRequest
{
    public required XAmzTargetGetTargetSelectionRules XAmzTarget { get; init; }
}
