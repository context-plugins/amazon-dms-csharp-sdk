using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the TestConnection operation.
/// </summary>
public sealed record TestConnectionRequest
{
    public required XAmzTargetTestConnection XAmzTarget { get; init; }
}
