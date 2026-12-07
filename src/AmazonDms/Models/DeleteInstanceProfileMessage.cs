using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record DeleteInstanceProfileMessage
{
    /// <summary>
    /// The identifier of the instance profile to delete.
    /// </summary>
    [JsonPropertyName("InstanceProfileIdentifier")]
    public required string InstanceProfileIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
