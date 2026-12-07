using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record GetTargetSelectionRulesMessage
{
    /// <summary>
    /// The migration project name or Amazon Resource Name (ARN).
    /// </summary>
    [JsonPropertyName("MigrationProjectIdentifier")]
    public required string MigrationProjectIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A JSON string that contains the source selection rules to convert into their target counterparts. For the selection rule format and examples, see Selection rules in DMS Schema Conversion. Usage: Accepts only source selection rules, where server-name in the object locator matches the source data provider. Supports only explicit rule actions. Does not support category-name in the object locator. Up to 10 rules are allowed.
    /// </summary>
    [JsonPropertyName("SelectionRules")]
    public required string SelectionRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
