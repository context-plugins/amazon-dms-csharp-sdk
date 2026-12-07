using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DatabaseResponse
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
    [JsonPropertyName("IpAddress")]
    public string? IpAddress { get; init; }

    /// <summary>
    /// The number of schemas in a Fleet Advisor collector inventory database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfSchemas")]
    public int? NumberOfSchemas { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Server")]
    public ServerShortInfoResponse? Server { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoftwareDetails")]
    public DatabaseInstanceSoftwareDetailsResponse? SoftwareDetails { get; init; }

    /// <summary>
    /// A list of collectors associated with the database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Collectors")]
    public IReadOnlyList<CollectorShortInfoResponse>? Collectors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DatabaseResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatabaseId.ValueEquals(other.DatabaseId)
            && DatabaseName.ValueEquals(other.DatabaseName)
            && IpAddress.ValueEquals(other.IpAddress)
            && NumberOfSchemas.ValueEquals(other.NumberOfSchemas)
            && Server.ValueEquals(other.Server)
            && SoftwareDetails.ValueEquals(other.SoftwareDetails)
            && Collectors.ValueEquals(other.Collectors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatabaseId);
        hash.AddValue(DatabaseName);
        hash.AddValue(IpAddress);
        hash.AddValue(NumberOfSchemas);
        hash.AddValue(Server);
        hash.AddValue(SoftwareDetails);
        hash.AddValue(Collectors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
