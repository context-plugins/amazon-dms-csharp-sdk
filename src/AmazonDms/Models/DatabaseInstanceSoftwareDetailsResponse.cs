using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DatabaseInstanceSoftwareDetailsResponse
{
    /// <summary>
    /// The database engine of a database in a Fleet Advisor collector inventory, for example Microsoft SQL Server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The database engine version of a database in a Fleet Advisor collector inventory, for example 2019.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The database engine edition of a database in a Fleet Advisor collector inventory, for example Express.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineEdition")]
    public string? EngineEdition { get; init; }

    /// <summary>
    /// The service pack level of the database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServicePack")]
    public string? ServicePack { get; init; }

    /// <summary>
    /// The support level of the database, for example Mainstream support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportLevel")]
    public string? SupportLevel { get; init; }

    /// <summary>
    /// The operating system architecture of the database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OsArchitecture")]
    public int? OsArchitecture { get; init; }

    /// <summary>
    /// Information about the database engine software, for example Mainstream support ends on November 14th, 2024.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tooltip")]
    public string? Tooltip { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
