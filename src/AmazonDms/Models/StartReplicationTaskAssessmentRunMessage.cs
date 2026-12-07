using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record StartReplicationTaskAssessmentRunMessage
{
    /// <summary>
    /// Amazon Resource Name (ARN) of the migration task associated with the premigration assessment run that you want to start.
    /// </summary>
    [JsonPropertyName("ReplicationTaskArn")]
    public required string ReplicationTaskArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ARN of the service role needed to start the assessment run. The role must allow the iam:PassRole action.
    /// </summary>
    [JsonPropertyName("ServiceAccessRoleArn")]
    public required string ServiceAccessRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Amazon S3 bucket where you want DMS to store the results of this assessment run.
    /// </summary>
    [JsonPropertyName("ResultLocationBucket")]
    public required string ResultLocationBucket
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Folder within an Amazon S3 bucket where you want DMS to store the results of this assessment run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultLocationFolder")]
    public string? ResultLocationFolder { get; init; }

    /// <summary>
    /// Encryption mode that you can specify to encrypt the results of this assessment run. If you don't specify this request parameter, DMS stores the assessment run results without encryption. You can specify one of the options following: "SSE_S3" – The server-side encryption provided as a default by Amazon S3. "SSE_KMS" – Key Management Service (KMS) encryption. This encryption can use either a custom KMS encryption key that you specify or the default KMS encryption key that DMS provides.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultEncryptionMode")]
    public string? ResultEncryptionMode { get; init; }

    /// <summary>
    /// ARN of a custom KMS encryption key that you specify when you set ResultEncryptionMode to "SSE_KMS".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultKmsKeyArn")]
    public string? ResultKmsKeyArn { get; init; }

    /// <summary>
    /// Unique name to identify the assessment run.
    /// </summary>
    [JsonPropertyName("AssessmentRunName")]
    public required string AssessmentRunName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Space-separated list of names for specific individual assessments that you want to include. These names come from the default list of individual assessments that DMS supports for the associated migration task. This task is specified by ReplicationTaskArn. You can't set a value for IncludeOnly if you also set a value for Exclude in the API operation. To identify the names of the default individual assessments that DMS supports for the associated migration task, run the DescribeApplicableIndividualAssessments operation using its own ReplicationTaskArn request parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeOnly")]
    public IReadOnlyList<string>? IncludeOnly { get; init; }

    /// <summary>
    /// Space-separated list of names for specific individual assessments that you want to exclude. These names come from the default list of individual assessments that DMS supports for the associated migration task. This task is specified by ReplicationTaskArn. You can't set a value for Exclude if you also set a value for IncludeOnly in the API operation. To identify the names of the default individual assessments that DMS supports for the associated migration task, run the DescribeApplicableIndividualAssessments operation using its own ReplicationTaskArn request parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Exclude")]
    public IReadOnlyList<string>? Exclude { get; init; }

    /// <summary>
    /// One or more tags to be assigned to the premigration assessment run that you want to start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartReplicationTaskAssessmentRunMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationTaskArn.ValueEquals(other.ReplicationTaskArn)
            && ServiceAccessRoleArn.ValueEquals(other.ServiceAccessRoleArn)
            && ResultLocationBucket.ValueEquals(other.ResultLocationBucket)
            && ResultLocationFolder.ValueEquals(other.ResultLocationFolder)
            && ResultEncryptionMode.ValueEquals(other.ResultEncryptionMode)
            && ResultKmsKeyArn.ValueEquals(other.ResultKmsKeyArn)
            && AssessmentRunName.ValueEquals(other.AssessmentRunName)
            && IncludeOnly.ValueEquals(other.IncludeOnly)
            && Exclude.ValueEquals(other.Exclude)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationTaskArn);
        hash.AddValue(ServiceAccessRoleArn);
        hash.AddValue(ResultLocationBucket);
        hash.AddValue(ResultLocationFolder);
        hash.AddValue(ResultEncryptionMode);
        hash.AddValue(ResultKmsKeyArn);
        hash.AddValue(AssessmentRunName);
        hash.AddValue(IncludeOnly);
        hash.AddValue(Exclude);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
