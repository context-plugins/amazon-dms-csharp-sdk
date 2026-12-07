using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record DataProviderSettings
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RedshiftSettings")]
    public RedshiftDataProviderSettings? RedshiftSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostgreSqlSettings")]
    public PostgreSqlDataProviderSettings? PostgreSqlSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MySqlSettings")]
    public MySqlDataProviderSettings? MySqlSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OracleSettings")]
    public OracleDataProviderSettings? OracleSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SybaseAseSettings")]
    public SybaseAseDataProviderSettings? SybaseAseSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MicrosoftSqlServerSettings")]
    public MicrosoftSqlServerDataProviderSettings? MicrosoftSqlServerSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocDbSettings")]
    public DocDbDataProviderSettings? DocDbSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MariaDbSettings")]
    public MariaDbDataProviderSettings? MariaDbSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IbmDb2LuwSettings")]
    public IbmDb2LuwDataProviderSettings? IbmDb2LuwSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IbmDb2zOsSettings")]
    public IbmDb2ZOsDataProviderSettings? IbmDb2ZOsSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MongoDbSettings")]
    public MongoDbDataProviderSettings? MongoDbSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
