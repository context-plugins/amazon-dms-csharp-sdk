using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the ImportCertificate operation.
/// </summary>
public sealed record ImportCertificateRequest
{
    public required XAmzTargetImportCertificate XAmzTarget { get; init; }
}
