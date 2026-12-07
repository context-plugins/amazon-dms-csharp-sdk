using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DeleteCertificate operation.
/// </summary>
public sealed record DeleteCertificateRequest
{
    public required XAmzTargetDeleteCertificate XAmzTarget { get; init; }
}
