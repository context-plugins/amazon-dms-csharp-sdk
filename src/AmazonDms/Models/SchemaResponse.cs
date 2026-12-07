using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record SchemaResponse
{
    /// <summary>
    /// The number of lines of code in a schema in a Fleet Advisor collector inventory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeLineCount")]
    public int? CodeLineCount { get; init; }

    /// <summary>
    /// The size level of the code in a schema in a Fleet Advisor collector inventory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeSize")]
    public int? CodeSize { get; init; }

    /// <summary>
    /// The complexity level of the code in a schema in a Fleet Advisor collector inventory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Complexity")]
    public string? Complexity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Server")]
    public ServerShortInfoResponse? Server { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseInstance")]
    public DatabaseShortInfoResponse? DatabaseInstance { get; init; }

    /// <summary>
    /// The ID of a schema in a Fleet Advisor collector inventory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SchemaId")]
    public string? SchemaId { get; init; }

    /// <summary>
    /// The name of a schema in a Fleet Advisor collector inventory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SchemaName")]
    public string? SchemaName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginalSchema")]
    public SchemaShortInfoResponse? OriginalSchema { get; init; }

    /// <summary>
    /// The similarity value for a schema in a Fleet Advisor collector inventory. A higher similarity value indicates that a schema is likely to be a duplicate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Similarity")]
    public double? Similarity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
