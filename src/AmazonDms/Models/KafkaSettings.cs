using System.Text.Json.Serialization;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record KafkaSettings
{
    /// <summary>
    /// A comma-separated list of one or more broker locations in your Kafka cluster that host your Kafka instance. Specify each broker location in the form broker-hostname-or-ip:port . For example, "ec2-12-345-678-901.compute-1.amazonaws.com:2345". For more information and examples of specifying a list of broker locations, see Using Apache Kafka as a target for Database Migration Service in the Database Migration Service User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Broker")]
    public string? Broker { get; init; }

    /// <summary>
    /// The topic to which you migrate the data. If you don't specify a topic, DMS specifies "kafka-default-topic" as the migration topic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Topic")]
    public string? Topic { get; init; }

    /// <summary>
    /// The output format for the records created on the endpoint. The message format is JSON (default) or JSON_UNFORMATTED (a single line with no tab).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MessageFormat")]
    public MessageFormat? MessageFormat { get; init; }

    /// <summary>
    /// Provides detailed transaction information from the source database. This information includes a commit timestamp, a log position, and values for transaction_id, previous transaction_id, and transaction_record_id (the record offset within a transaction). The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeTransactionDetails")]
    public bool? IncludeTransactionDetails { get; init; }

    /// <summary>
    /// Shows the partition value within the Kafka message output unless the partition type is schema-table-type. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludePartitionValue")]
    public bool? IncludePartitionValue { get; init; }

    /// <summary>
    /// Prefixes schema and table names to partition values, when the partition type is primary-key-type. Doing this increases data distribution among Kafka partitions. For example, suppose that a SysBench schema has thousands of tables and each table has only limited range for a primary key. In this case, the same primary key is sent from thousands of tables to the same partition, which causes throttling. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartitionIncludeSchemaTable")]
    public bool? PartitionIncludeSchemaTable { get; init; }

    /// <summary>
    /// Includes any data definition language (DDL) operations that change the table in the control data, such as rename-table, drop-table, add-column, drop-column, and rename-column. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeTableAlterOperations")]
    public bool? IncludeTableAlterOperations { get; init; }

    /// <summary>
    /// Shows detailed control information for table definition, column definition, and table and column changes in the Kafka message output. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeControlDetails")]
    public bool? IncludeControlDetails { get; init; }

    /// <summary>
    /// The maximum size in bytes for records created on the endpoint The default is 1,000,000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MessageMaxBytes")]
    public int? MessageMaxBytes { get; init; }

    /// <summary>
    /// Include NULL and empty columns for records migrated to the endpoint. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeNullAndEmpty")]
    public bool? IncludeNullAndEmpty { get; init; }

    /// <summary>
    /// Set secure connection to a Kafka target endpoint using Transport Layer Security (TLS). Options include ssl-encryption, ssl-authentication, and sasl-ssl. sasl-ssl requires SaslUsername and SaslPassword.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityProtocol")]
    public SecurityProtocol? SecurityProtocol { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the client certificate used to securely connect to a Kafka target endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SslClientCertificateArn")]
    public string? SslClientCertificateArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the client private key used to securely connect to a Kafka target endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SslClientKeyArn")]
    public string? SslClientKeyArn { get; init; }

    /// <summary>
    /// The password for the client private key used to securely connect to a Kafka target endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SslClientKeyPassword")]
    public string? SslClientKeyPassword { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the private certificate authority (CA) cert that DMS uses to securely connect to your Kafka target endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SslCaCertificateArn")]
    public string? SslCaCertificateArn { get; init; }

    /// <summary>
    /// The secure user name you created when you first set up your MSK cluster to validate a client identity and make an encrypted connection between server and client using SASL-SSL authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaslUsername")]
    public string? SaslUsername { get; init; }

    /// <summary>
    /// The secure password you created when you first set up your MSK cluster to validate a client identity and make an encrypted connection between server and client using SASL-SSL authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaslPassword")]
    public string? SaslPassword { get; init; }

    /// <summary>
    /// Set this optional parameter to true to avoid adding a '0x' prefix to raw data in hexadecimal format. For example, by default, DMS adds a '0x' prefix to the LOB column type in hexadecimal format moving from an Oracle source to a Kafka target. Use the NoHexPrefix endpoint setting to enable migration of RAW data type columns without adding the '0x' prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NoHexPrefix")]
    public bool? NoHexPrefix { get; init; }

    /// <summary>
    /// For SASL/SSL authentication, DMS supports the SCRAM-SHA-512 mechanism by default. DMS versions 3.5.0 and later also support the PLAIN mechanism. To use the PLAIN mechanism, set this parameter to PLAIN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaslMechanism")]
    public SaslMechanism? SaslMechanism { get; init; }

    /// <summary>
    /// Sets hostname verification for the certificate. This setting is supported in DMS version 3.5.1 and later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SslEndpointIdentificationAlgorithm")]
    public SslEndpointIdentificationAlgorithm? SslEndpointIdentificationAlgorithm { get; init; }

    /// <summary>
    /// Specifies using the large integer value with Kafka.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseLargeIntegerValue")]
    public bool? UseLargeIntegerValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
