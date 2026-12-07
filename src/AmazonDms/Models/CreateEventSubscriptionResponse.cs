using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record CreateEventSubscriptionResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventSubscription")]
    public EventSubscription? EventSubscription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
