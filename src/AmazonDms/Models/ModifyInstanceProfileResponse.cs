using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ModifyInstanceProfileResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceProfile")]
    public InstanceProfile? InstanceProfile { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
