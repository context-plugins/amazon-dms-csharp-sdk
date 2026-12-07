using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record CreateReplicationTaskMessage
{
    /// <summary>
    /// An identifier for the replication task. Constraints: Must contain 1-255 alphanumeric characters or hyphens. First character must be a letter. Cannot end with a hyphen or contain two consecutive hyphens.
    /// </summary>
    [JsonPropertyName("ReplicationTaskIdentifier")]
    public required string ReplicationTaskIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An Amazon Resource Name (ARN) that uniquely identifies the source endpoint.
    /// </summary>
    [JsonPropertyName("SourceEndpointArn")]
    public required string SourceEndpointArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An Amazon Resource Name (ARN) that uniquely identifies the target endpoint.
    /// </summary>
    [JsonPropertyName("TargetEndpointArn")]
    public required string TargetEndpointArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of a replication instance.
    /// </summary>
    [JsonPropertyName("ReplicationInstanceArn")]
    public required string ReplicationInstanceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The migration type. Valid values: full-load | cdc | full-load-and-cdc
    /// </summary>
    [JsonPropertyName("MigrationType")]
    public required MigrationType MigrationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The table mappings for the task, in JSON format. For more information, see Using Table Mapping to Specify Task Settings in the Database Migration Service User Guide.
    /// </summary>
    [JsonPropertyName("TableMappings")]
    public required string TableMappings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Overall settings for the task, in JSON format. For more information, see Specifying Task Settings for Database Migration Service Tasks in the Database Migration Service User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationTaskSettings")]
    public string? ReplicationTaskSettings { get; init; }

    /// <summary>
    /// Indicates the start time for a change data capture (CDC) operation. Use either CdcStartTime or CdcStartPosition to specify when you want a CDC operation to start. Specifying both values results in an error. Timestamp Example: --cdc-start-time “2018-03-08T12:12:12”
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CdcStartTime")]
    public DateTimeOffset? CdcStartTime { get; init; }

    /// <summary>
    /// Indicates when you want a change data capture (CDC) operation to start. Use either CdcStartPosition or CdcStartTime to specify when you want a CDC operation to start. Specifying both values results in an error. The value can be in date, checkpoint, or LSN/SCN format. Date Example: --cdc-start-position “2018-03-08T12:12:12” Checkpoint Example: --cdc-start-position "checkpoint:V1#27#mysql-bin-changelog.157832:1975:-1:2002:677883278264080:mysql-bin-changelog.157832:1876#0#0#*#0#93" LSN Example: --cdc-start-position “mysql-bin-changelog.000024:373” When you use this task setting with a source Post
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CdcStartPosition")]
    public string? CdcStartPosition { get; init; }

    /// <summary>
    /// Indicates when you want a change data capture (CDC) operation to stop. The value can be either server time or commit time. Server time example: --cdc-stop-position “server_time:2018-02-09T12:12:12” Commit time example: --cdc-stop-position “commit_time:2018-02-09T12:12:12“
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CdcStopPosition")]
    public string? CdcStopPosition { get; init; }

    /// <summary>
    /// One or more tags to be assigned to the replication task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Supplemental information that the task requires to migrate the data for certain source and target endpoints. For more information, see Specifying Supplemental Data for Task Settings in the Database Migration Service User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskData")]
    public string? TaskData { get; init; }

    /// <summary>
    /// A friendly name for the resource identifier at the end of the EndpointArn response parameter that is returned in the created Endpoint object. The value for this parameter can have up to 31 characters. It can contain only ASCII letters, digits, and hyphen ('-'). Also, it can't end with a hyphen or contain two consecutive hyphens, and can only begin with a letter, such as Example-App-ARN1. For example, this value might result in the EndpointArn value arn:aws:dms:eu-west-1:012345678901:rep:Example-App-ARN1. If you don't specify a ResourceIdentifier value, DMS generates a default identifier value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIdentifier")]
    public string? ResourceIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateReplicationTaskMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationTaskIdentifier.ValueEquals(other.ReplicationTaskIdentifier)
            && SourceEndpointArn.ValueEquals(other.SourceEndpointArn)
            && TargetEndpointArn.ValueEquals(other.TargetEndpointArn)
            && ReplicationInstanceArn.ValueEquals(other.ReplicationInstanceArn)
            && MigrationType.ValueEquals(other.MigrationType)
            && TableMappings.ValueEquals(other.TableMappings)
            && ReplicationTaskSettings.ValueEquals(other.ReplicationTaskSettings)
            && CdcStartTime.ValueEquals(other.CdcStartTime)
            && CdcStartPosition.ValueEquals(other.CdcStartPosition)
            && CdcStopPosition.ValueEquals(other.CdcStopPosition)
            && Tags.ValueEquals(other.Tags)
            && TaskData.ValueEquals(other.TaskData)
            && ResourceIdentifier.ValueEquals(other.ResourceIdentifier)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationTaskIdentifier);
        hash.AddValue(SourceEndpointArn);
        hash.AddValue(TargetEndpointArn);
        hash.AddValue(ReplicationInstanceArn);
        hash.AddValue(MigrationType);
        hash.AddValue(TableMappings);
        hash.AddValue(ReplicationTaskSettings);
        hash.AddValue(CdcStartTime);
        hash.AddValue(CdcStartPosition);
        hash.AddValue(CdcStopPosition);
        hash.AddValue(Tags);
        hash.AddValue(TaskData);
        hash.AddValue(ResourceIdentifier);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
