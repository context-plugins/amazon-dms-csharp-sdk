using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record KerberosAuthenticationSettings
{
    /// <summary>
    /// Specifies the ID of the secret that stores the key cache file required for kerberos authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyCacheSecretId")]
    public string? KeyCacheSecretId { get; init; }

    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of the IAM role that grants Amazon Web Services DMS access to the secret containing key cache file for the kerberos authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyCacheSecretIamArn")]
    public string? KeyCacheSecretIamArn { get; init; }

    /// <summary>
    /// Specifies the contents of krb5 configuration file required for kerberos authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Krb5FileContents")]
    public string? Krb5FileContents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
