using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ProvisionData
{
    /// <summary>
    /// The current provisioning state
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionState")]
    public string? ProvisionState { get; init; }

    /// <summary>
    /// The number of capacity units the replication is using.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedCapacityUnits")]
    public int? ProvisionedCapacityUnits { get; init; }

    /// <summary>
    /// The timestamp when DMS provisioned replication resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateProvisioned")]
    public DateTimeOffset? DateProvisioned { get; init; }

    /// <summary>
    /// Whether the new provisioning is available to the replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsNewProvisioningAvailable")]
    public bool? IsNewProvisioningAvailable { get; init; }

    /// <summary>
    /// The timestamp when provisioning became available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateNewProvisioningDataAvailable")]
    public DateTimeOffset? DateNewProvisioningDataAvailable { get; init; }

    /// <summary>
    /// A message describing the reason that DMS provisioned new resources for the serverless replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReasonForNewProvisioningData")]
    public string? ReasonForNewProvisioningData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
