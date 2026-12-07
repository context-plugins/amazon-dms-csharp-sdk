using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DataProviderDescriptorDefinition
{
    /// <summary>
    /// The name or Amazon Resource Name (ARN) of the data provider.
    /// </summary>
    [JsonPropertyName("DataProviderIdentifier")]
    public required string DataProviderIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the Amazon Web Services Secrets Manager Secret used to store access credentials for the data provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerSecretId")]
    public string? SecretsManagerSecretId { get; init; }

    /// <summary>
    /// The ARN of the role used to access Amazon Web Services Secrets Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretsManagerAccessRoleArn")]
    public string? SecretsManagerAccessRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
