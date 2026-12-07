using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record CreateEndpointMessage
{
    /// <summary>
    /// The database endpoint identifier. Identifiers must begin with a letter and must contain only ASCII letters, digits, and hyphens. They can't end with a hyphen, or contain two consecutive hyphens.
    /// </summary>
    [JsonPropertyName("EndpointIdentifier")]
    public required string EndpointIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of endpoint. Valid values are source and target.
    /// </summary>
    [JsonPropertyName("EndpointType")]
    public required EndpointType EndpointType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of engine for the endpoint. Valid values, depending on the EndpointType value, include "mysql", "oracle", "postgres", "mariadb", "aurora", "aurora-postgresql", "opensearch", "redshift", "s3", "db2", "db2-zos", "azuredb", "sybase", "dynamodb", "mongodb", "kinesis", "kafka", "elasticsearch", "docdb", "sqlserver", "neptune", "babelfish", redshift-serverless, aurora-serverless, aurora-postgresql-serverless, gcp-mysql, azure-sql-managed-instance, redis, dms-transfer.
    /// </summary>
    [JsonPropertyName("EngineName")]
    public required string EngineName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user name to be used to log in to the endpoint database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Username")]
    public string? Username { get; init; }

    /// <summary>
    /// The password to be used to log in to the endpoint database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Password")]
    public string? Password { get; init; }

    /// <summary>
    /// The name of the server where the endpoint database resides.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerName")]
    public string? ServerName { get; init; }

    /// <summary>
    /// The port used by the endpoint database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The name of the endpoint database. For a MySQL source or target endpoint, do not specify DatabaseName. To migrate to a specific database, use this setting and targetDbType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseName")]
    public string? DatabaseName { get; init; }

    /// <summary>
    /// Additional attributes associated with the connection. Each attribute is specified as a name-value pair associated by an equal sign (=). Multiple attributes are separated by a semicolon (;) with no additional white space. For information on the attributes available for connecting your source or target endpoint, see Working with DMS Endpoints in the Database Migration Service User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraConnectionAttributes")]
    public string? ExtraConnectionAttributes { get; init; }

    /// <summary>
    /// An KMS key identifier that is used to encrypt the connection parameters for the endpoint. If you don't specify a value for the KmsKeyId parameter, then DMS uses your default encryption key. KMS creates the default encryption key for your Amazon Web Services account. Your Amazon Web Services account has a different default encryption key for each Amazon Web Services Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// One or more tags to be assigned to the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateArn")]
    public string? CertificateArn { get; init; }

    /// <summary>
    /// The Secure Sockets Layer (SSL) mode to use for the SSL connection. The default is none
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SslMode")]
    public SslMode? SslMode { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the service access role that you want to use to create the endpoint. The role must allow the iam:PassRole action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceAccessRoleArn")]
    public string? ServiceAccessRoleArn { get; init; }

    /// <summary>
    /// The external table definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExternalTableDefinition")]
    public string? ExternalTableDefinition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DynamoDbSettings")]
    public DynamoDbSettings? DynamoDbSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Settings")]
    public S3Settings? S3Settings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DmsTransferSettings")]
    public DmsTransferSettings? DmsTransferSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MongoDbSettings")]
    public MongoDbSettings? MongoDbSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KinesisSettings")]
    public KinesisSettings? KinesisSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KafkaSettings")]
    public KafkaSettings? KafkaSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticsearchSettings")]
    public ElasticsearchSettings? ElasticsearchSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NeptuneSettings")]
    public NeptuneSettings? NeptuneSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedshiftSettings")]
    public RedshiftSettings? RedshiftSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostgreSQLSettings")]
    public PostgreSqlSettings? PostgreSqlSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MySQLSettings")]
    public MySqlSettings? MySqlSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OracleSettings")]
    public OracleSettings? OracleSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SybaseSettings")]
    public SybaseSettings? SybaseSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MicrosoftSQLServerSettings")]
    public MicrosoftSqlServerSettings? MicrosoftSqlServerSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IBMDb2Settings")]
    public IbmDb2Settings? IbmDb2Settings { get; init; }

    /// <summary>
    /// A friendly name for the resource identifier at the end of the EndpointArn response parameter that is returned in the created Endpoint object. The value for this parameter can have up to 31 characters. It can contain only ASCII letters, digits, and hyphen ('-'). Also, it can't end with a hyphen or contain two consecutive hyphens, and can only begin with a letter, such as Example-App-ARN1. For example, this value might result in the EndpointArn value arn:aws:dms:eu-west-1:012345678901:rep:Example-App-ARN1. If you don't specify a ResourceIdentifier value, DMS generates a default identifier value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIdentifier")]
    public string? ResourceIdentifier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocDbSettings")]
    public DocDbSettings? DocDbSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedisSettings")]
    public RedisSettings? RedisSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GcpMySQLSettings")]
    public GcpMySqlSettings? GcpMySqlSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimestreamSettings")]
    public TimestreamSettings? TimestreamSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateEndpointMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EndpointIdentifier.ValueEquals(other.EndpointIdentifier)
            && EndpointType.ValueEquals(other.EndpointType)
            && EngineName.ValueEquals(other.EngineName)
            && Username.ValueEquals(other.Username)
            && Password.ValueEquals(other.Password)
            && ServerName.ValueEquals(other.ServerName)
            && Port.ValueEquals(other.Port)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && ExtraConnectionAttributes.ValueEquals(other.ExtraConnectionAttributes)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && Tags.ValueEquals(other.Tags)
            && CertificateArn.ValueEquals(other.CertificateArn)
            && SslMode.ValueEquals(other.SslMode)
            && ServiceAccessRoleArn.ValueEquals(other.ServiceAccessRoleArn)
            && ExternalTableDefinition.ValueEquals(other.ExternalTableDefinition)
            && DynamoDbSettings.ValueEquals(other.DynamoDbSettings)
            && S3Settings.ValueEquals(other.S3Settings)
            && DmsTransferSettings.ValueEquals(other.DmsTransferSettings)
            && MongoDbSettings.ValueEquals(other.MongoDbSettings)
            && KinesisSettings.ValueEquals(other.KinesisSettings)
            && KafkaSettings.ValueEquals(other.KafkaSettings)
            && ElasticsearchSettings.ValueEquals(other.ElasticsearchSettings)
            && NeptuneSettings.ValueEquals(other.NeptuneSettings)
            && RedshiftSettings.ValueEquals(other.RedshiftSettings)
            && PostgreSqlSettings.ValueEquals(other.PostgreSqlSettings)
            && MySqlSettings.ValueEquals(other.MySqlSettings)
            && OracleSettings.ValueEquals(other.OracleSettings)
            && SybaseSettings.ValueEquals(other.SybaseSettings)
            && MicrosoftSqlServerSettings.ValueEquals(other.MicrosoftSqlServerSettings)
            && IbmDb2Settings.ValueEquals(other.IbmDb2Settings)
            && ResourceIdentifier.ValueEquals(other.ResourceIdentifier)
            && DocDbSettings.ValueEquals(other.DocDbSettings)
            && RedisSettings.ValueEquals(other.RedisSettings)
            && GcpMySqlSettings.ValueEquals(other.GcpMySqlSettings)
            && TimestreamSettings.ValueEquals(other.TimestreamSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EndpointIdentifier);
        hash.AddValue(EndpointType);
        hash.AddValue(EngineName);
        hash.AddValue(Username);
        hash.AddValue(Password);
        hash.AddValue(ServerName);
        hash.AddValue(Port);
        hash.AddValue(DatabaseName);
        hash.AddValue(ExtraConnectionAttributes);
        hash.AddValue(KmsKeyId);
        hash.AddValue(Tags);
        hash.AddValue(CertificateArn);
        hash.AddValue(SslMode);
        hash.AddValue(ServiceAccessRoleArn);
        hash.AddValue(ExternalTableDefinition);
        hash.AddValue(DynamoDbSettings);
        hash.AddValue(S3Settings);
        hash.AddValue(DmsTransferSettings);
        hash.AddValue(MongoDbSettings);
        hash.AddValue(KinesisSettings);
        hash.AddValue(KafkaSettings);
        hash.AddValue(ElasticsearchSettings);
        hash.AddValue(NeptuneSettings);
        hash.AddValue(RedshiftSettings);
        hash.AddValue(PostgreSqlSettings);
        hash.AddValue(MySqlSettings);
        hash.AddValue(OracleSettings);
        hash.AddValue(SybaseSettings);
        hash.AddValue(MicrosoftSqlServerSettings);
        hash.AddValue(IbmDb2Settings);
        hash.AddValue(ResourceIdentifier);
        hash.AddValue(DocDbSettings);
        hash.AddValue(RedisSettings);
        hash.AddValue(GcpMySqlSettings);
        hash.AddValue(TimestreamSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
