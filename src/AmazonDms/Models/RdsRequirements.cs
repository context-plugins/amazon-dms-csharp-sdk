using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record RdsRequirements
{
    /// <summary>
    /// The required target Amazon RDS engine edition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineEdition")]
    public string? EngineEdition { get; init; }

    /// <summary>
    /// The required number of virtual CPUs (vCPU) on the Amazon RDS DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceVcpu")]
    public double? InstanceVcpu { get; init; }

    /// <summary>
    /// The required memory on the Amazon RDS DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMemory")]
    public double? InstanceMemory { get; init; }

    /// <summary>
    /// The required Amazon RDS DB instance storage size.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageSize")]
    public int? StorageSize { get; init; }

    /// <summary>
    /// The required number of I/O operations completed each second (IOPS) on your Amazon RDS DB instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageIops")]
    public int? StorageIops { get; init; }

    /// <summary>
    /// The required deployment option for the Amazon RDS DB instance. Valid values include "MULTI_AZ" for Multi-AZ deployments and "SINGLE_AZ" for Single-AZ deployments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeploymentOption")]
    public string? DeploymentOption { get; init; }

    /// <summary>
    /// The required target Amazon RDS engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
