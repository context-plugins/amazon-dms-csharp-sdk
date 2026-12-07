using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record EventSubscription
{
    /// <summary>
    /// The Amazon Web Services customer account associated with the DMS event notification subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerAwsId")]
    public string? CustomerAwsId { get; init; }

    /// <summary>
    /// The DMS event notification subscription Id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustSubscriptionId")]
    public string? CustSubscriptionId { get; init; }

    /// <summary>
    /// The topic ARN of the DMS event notification subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnsTopicArn")]
    public string? SnsTopicArn { get; init; }

    /// <summary>
    /// The status of the DMS event notification subscription. Constraints: Can be one of the following: creating | modifying | deleting | active | no-permission | topic-not-exist The status "no-permission" indicates that DMS no longer has permission to post to the SNS topic. The status "topic-not-exist" indicates that the topic was deleted after the subscription was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The time the DMS event notification subscription was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubscriptionCreationTime")]
    public string? SubscriptionCreationTime { get; init; }

    /// <summary>
    /// The type of DMS resource that generates events. Valid values: replication-instance | replication-server | security-group | replication-task
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceType")]
    public string? SourceType { get; init; }

    /// <summary>
    /// A list of source Ids for the event subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceIdsList")]
    public IReadOnlyList<string>? SourceIdsList { get; init; }

    /// <summary>
    /// A lists of event categories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventCategoriesList")]
    public IReadOnlyList<string>? EventCategoriesList { get; init; }

    /// <summary>
    /// Boolean value that indicates if the event subscription is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventSubscription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomerAwsId.ValueEquals(other.CustomerAwsId)
            && CustSubscriptionId.ValueEquals(other.CustSubscriptionId)
            && SnsTopicArn.ValueEquals(other.SnsTopicArn)
            && Status.ValueEquals(other.Status)
            && SubscriptionCreationTime.ValueEquals(other.SubscriptionCreationTime)
            && SourceType.ValueEquals(other.SourceType)
            && SourceIdsList.ValueEquals(other.SourceIdsList)
            && EventCategoriesList.ValueEquals(other.EventCategoriesList)
            && Enabled.ValueEquals(other.Enabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomerAwsId);
        hash.AddValue(CustSubscriptionId);
        hash.AddValue(SnsTopicArn);
        hash.AddValue(Status);
        hash.AddValue(SubscriptionCreationTime);
        hash.AddValue(SourceType);
        hash.AddValue(SourceIdsList);
        hash.AddValue(EventCategoriesList);
        hash.AddValue(Enabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
