using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.Operations;

/// <summary>
/// The inputs of the StartExtensionPackAssociation operation.
/// </summary>
public sealed record StartExtensionPackAssociationRequest
{
    public required XAmzTargetStartExtensionPackAssociation XAmzTarget { get; init; }
}
