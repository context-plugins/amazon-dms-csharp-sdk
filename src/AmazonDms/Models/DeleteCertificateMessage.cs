using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DeleteCertificateMessage
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the certificate.
    /// </summary>
    [JsonPropertyName("CertificateArn")]
    public required string CertificateArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
