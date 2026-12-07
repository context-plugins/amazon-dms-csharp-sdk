using AmazonDms.Models.Enums;

namespace AmazonDms.Requests.AwsDatabaseMigrationService;

/// <summary>
/// The inputs of the DescribeCertificates operation.
/// </summary>
public sealed record DescribeCertificatesRequest
{
    public required XAmzTargetDescribeCertificates XAmzTarget { get; init; }
}
