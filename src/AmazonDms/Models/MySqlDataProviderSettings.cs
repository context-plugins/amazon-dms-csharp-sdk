using System.Text.Json.Serialization;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record MySqlDataProviderSettings
{
    /// <summary>
    /// The name of the MySQL server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerName")]
    public string? ServerName { get; init; }

    /// <summary>
    /// The port value for the MySQL data provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The SSL mode used to connect to the MySQL data provider. The default value is none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SslMode")]
    public SslModeMySqlDataProviderSettings? SslMode { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the certificate used for SSL connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateArn")]
    public string? CertificateArn { get; init; }

    /// <summary>
    /// The path for the Amazon S3 bucket that the application uses for accessing the user-defined schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Path")]
    public string? S3Path { get; init; }

    /// <summary>
    /// The ARN for the role the application uses to access its Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3AccessRoleArn")]
    public string? S3AccessRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
