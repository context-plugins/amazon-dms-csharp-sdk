using System.Text.Json.Serialization;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record MicrosoftSqlServerSettings
{
    /// <summary>
    /// Endpoint TCP port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The maximum size of the packets (in bytes) used to transfer data using BCP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BcpPacketSize")]
    public int? BcpPacketSize { get; init; }

    /// <summary>
    /// Database name for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseName")]
    public string? DatabaseName { get; init; }

    /// <summary>
    /// Specifies a file group for the DMS internal tables. When the replication task starts, all the internal DMS control tables (awsdms_ apply_exception, awsdms_apply, awsdms_changes) are created for the specified file group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ControlTablesFileGroup")]
    public string? ControlTablesFileGroup { get; init; }

    /// <summary>
    /// Endpoint connection password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Password")]
    public string? Password { get; init; }

    /// <summary>
    /// Cleans and recreates table metadata information on the replication instance when a mismatch occurs. An example is a situation where running an alter DDL statement on a table might result in different information about the table cached in the replication instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuerySingleAlwaysOnNode")]
    public bool? QuerySingleAlwaysOnNode { get; init; }

    /// <summary>
    /// When this attribute is set to Y, DMS only reads changes from transaction log backups and doesn't read from the active transaction log file during ongoing replication. Setting this parameter to Y enables you to control active transaction log file growth during full load and ongoing replication tasks. However, it can add some source latency to ongoing replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadBackupOnly")]
    public bool? ReadBackupOnly { get; init; }

    /// <summary>
    /// Use this attribute to minimize the need to access the backup log and enable DMS to prevent truncation using one of the following two methods. Start transactions in the database: This is the default method. When this method is used, DMS prevents TLOG truncation by mimicking a transaction in the database. As long as such a transaction is open, changes that appear after the transaction started aren't truncated. If you need Microsoft Replication to be enabled in your database, then you must choose this method. Exclusively use sp_repldone within a single task: When this method is used, DMS reads th
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SafeguardPolicy")]
    public SafeguardPolicy? SafeguardPolicy { get; init; }

    /// <summary>
    /// Fully qualified domain name of the endpoint. For an Amazon RDS SQL Server instance, this is the output of DescribeDBInstances, in the Endpoint.Address field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerName")]
    public string? ServerName { get; init; }

    /// <summary>
    /// Endpoint connection user name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Username")]
    public string? Username { get; init; }

    /// <summary>
    /// Use this to attribute to transfer data for full-load operations using BCP. When the target table contains an identity column that does not exist in the source table, you must disable the use BCP for loading table option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseBcpFullLoad")]
    public bool? UseBcpFullLoad { get; init; }

    /// <summary>
    /// When this attribute is set to Y, DMS processes third-party transaction log backups if they are created in native format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseThirdPartyBackupDevice")]
    public bool? UseThirdPartyBackupDevice { get; init; }

    /// <summary>
    /// The full Amazon Resource Name (ARN) of the IAM role that specifies DMS as the trusted entity and grants the required permissions to access the value in SecretsManagerSecret. The role must allow the iam:PassRole action. SecretsManagerSecret has the value of the Amazon Web Services Secrets Manager secret that allows access to the SQL Server endpoint. You can specify one of two sets of values for these permissions. You can specify the values for this setting and SecretsManagerSecretId. Or you can specify clear-text values for UserName, Password, ServerName, and Port. You can't specify both. For m
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerAccessRoleArn")]
    public string? SecretsManagerAccessRoleArn { get; init; }

    /// <summary>
    /// The full ARN, partial ARN, or friendly name of the SecretsManagerSecret that contains the SQL Server endpoint connection details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerSecretId")]
    public string? SecretsManagerSecretId { get; init; }

    /// <summary>
    /// Use the TrimSpaceInChar source endpoint setting to right-trim data on CHAR and NCHAR data types during migration. Setting TrimSpaceInChar does not left-trim data. The default value is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrimSpaceInChar")]
    public bool? TrimSpaceInChar { get; init; }

    /// <summary>
    /// Indicates the mode used to fetch CDC data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TlogAccessMode")]
    public TlogAccessMode? TlogAccessMode { get; init; }

    /// <summary>
    /// Forces LOB lookup on inline LOB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForceLobLookup")]
    public bool? ForceLobLookup { get; init; }

    /// <summary>
    /// Specifies the authentication method to be used with Microsoft SQL Server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationMethod")]
    public AuthenticationMethodMicrosoftSqlServerSettings? AuthenticationMethod { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
