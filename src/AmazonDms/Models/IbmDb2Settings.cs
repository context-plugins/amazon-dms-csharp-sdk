using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record IbmDb2Settings
{
    /// <summary>
    /// Database name for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseName")]
    public string? DatabaseName { get; init; }

    /// <summary>
    /// Endpoint connection password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Password")]
    public string? Password { get; init; }

    /// <summary>
    /// Endpoint TCP port. The default value is 50000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// Fully qualified domain name of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerName")]
    public string? ServerName { get; init; }

    /// <summary>
    /// Enables ongoing replication (CDC) as a BOOLEAN value. The default is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SetDataCaptureChanges")]
    public bool? SetDataCaptureChanges { get; init; }

    /// <summary>
    /// For ongoing replication (CDC), use CurrentLSN to specify a log sequence number (LSN) where you want the replication to start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentLsn")]
    public string? CurrentLsn { get; init; }

    /// <summary>
    /// Maximum number of bytes per read, as a NUMBER value. The default is 64 KB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxKBytesPerRead")]
    public int? MaxKBytesPerRead { get; init; }

    /// <summary>
    /// Endpoint connection user name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Username")]
    public string? Username { get; init; }

    /// <summary>
    /// The full Amazon Resource Name (ARN) of the IAM role that specifies DMS as the trusted entity and grants the required permissions to access the value in SecretsManagerSecret. The role must allow the iam:PassRole action. SecretsManagerSecret has the value of the Amazon Web Services Secrets Manager secret that allows access to the Db2 LUW endpoint. You can specify one of two sets of values for these permissions. You can specify the values for this setting and SecretsManagerSecretId. Or you can specify clear-text values for UserName, Password, ServerName, and Port. You can't specify both. For more
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerAccessRoleArn")]
    public string? SecretsManagerAccessRoleArn { get; init; }

    /// <summary>
    /// The full ARN, partial ARN, or friendly name of the SecretsManagerSecret that contains the Db2 LUW endpoint connection details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerSecretId")]
    public string? SecretsManagerSecretId { get; init; }

    /// <summary>
    /// The amount of time (in milliseconds) before DMS times out operations performed by DMS on the Db2 target. The default value is 1200 (20 minutes).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadTimeout")]
    public int? LoadTimeout { get; init; }

    /// <summary>
    /// The size (in KB) of the in-memory file write buffer used when generating .csv files on the local disk on the DMS replication instance. The default value is 1024 (1 MB).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WriteBufferSize")]
    public int? WriteBufferSize { get; init; }

    /// <summary>
    /// Specifies the maximum size (in KB) of .csv files used to transfer data to Db2 LUW.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxFileSize")]
    public int? MaxFileSize { get; init; }

    /// <summary>
    /// If true, DMS saves any .csv files to the Db2 LUW target that were used to replicate data. DMS uses these files for analysis and troubleshooting. The default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeepCsvFiles")]
    public bool? KeepCsvFiles { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
