using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DatabaseShortInfoResponse
{
    /// <summary>
    /// The ID of a database in a Fleet Advisor collector inventory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseId")]
    public string? DatabaseId { get; init; }

    /// <summary>
    /// The name of a database in a Fleet Advisor collector inventory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseName")]
    public string? DatabaseName { get; init; }

    /// <summary>
    /// The IP address of a database in a Fleet Advisor collector inventory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseIpAddress")]
    public string? DatabaseIpAddress { get; init; }

    /// <summary>
    /// The database engine of a database in a Fleet Advisor collector inventory, for example PostgreSQL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseEngine")]
    public string? DatabaseEngine { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
