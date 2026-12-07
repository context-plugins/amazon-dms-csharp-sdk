using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record FleetAdvisorSchemaObjectResponse
{
    /// <summary>
    /// The ID of a schema object in a Fleet Advisor collector inventory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SchemaId")]
    public string? SchemaId { get; init; }

    /// <summary>
    /// The type of the schema object, as reported by the database engine. Examples include the following: function trigger SYSTEM_TABLE QUEUE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObjectType")]
    public string? ObjectType { get; init; }

    /// <summary>
    /// The number of objects in a schema object in a Fleet Advisor collector inventory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfObjects")]
    public int? NumberOfObjects { get; init; }

    /// <summary>
    /// The number of lines of code in a schema object in a Fleet Advisor collector inventory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeLineCount")]
    public int? CodeLineCount { get; init; }

    /// <summary>
    /// The size level of the code in a schema object in a Fleet Advisor collector inventory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeSize")]
    public int? CodeSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
