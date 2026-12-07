using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record ExportMetadataModelAssessmentMessage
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
    /// A JSON string that identifies the metadata models to export a conversion assessment report for. For the selection rule format and examples, see Selection rules in DMS Schema Conversion. Usage: Accepts only source selection rules, where server-name in the object locator matches the source data provider. Supports only explicit rule actions.
    /// </summary>
    [JsonPropertyName("SelectionRules")]
    public required string SelectionRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the assessment file to create in your Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileName")]
    public string? FileName { get; init; }

    /// <summary>
    /// The file format of the assessment file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssessmentReportTypes")]
    public IReadOnlyList<AssessmentReportType>? AssessmentReportTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExportMetadataModelAssessmentMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MigrationProjectIdentifier.ValueEquals(other.MigrationProjectIdentifier)
            && SelectionRules.ValueEquals(other.SelectionRules)
            && FileName.ValueEquals(other.FileName)
            && AssessmentReportTypes.ValueEquals(other.AssessmentReportTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MigrationProjectIdentifier);
        hash.AddValue(SelectionRules);
        hash.AddValue(FileName);
        hash.AddValue(AssessmentReportTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
