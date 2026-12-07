using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record StartMetadataModelExportToTargetMessage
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
    /// A JSON string that identifies the metadata models to export to the target database. For the selection rule format and examples, see Selection rules in DMS Schema Conversion. Usage: Accepts only target selection rules, where server-name in the object locator matches the target data provider. Supports explicit, include, and exclude rule actions.
    /// </summary>
    [JsonPropertyName("SelectionRules")]
    public required string SelectionRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether to overwrite the extension pack if one already exists on the target database. The default value is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverwriteExtensionPack")]
    public bool? OverwriteExtensionPack { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
