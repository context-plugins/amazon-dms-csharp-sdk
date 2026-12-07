using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDms.Core.Extensions;
using AmazonDms.Core.Models;
using AmazonDms.Models.Enums;

namespace AmazonDms.Models;

public record Replication
{
    /// <summary>
    /// The identifier for the ReplicationConfig associated with the replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationConfigIdentifier")]
    public string? ReplicationConfigIdentifier { get; init; }

    /// <summary>
    /// The Amazon Resource Name for the ReplicationConfig associated with the replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationConfigArn")]
    public string? ReplicationConfigArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name for an existing Endpoint the serverless replication uses for its data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceEndpointArn")]
    public string? SourceEndpointArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name for an existing Endpoint the serverless replication uses for its data target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetEndpointArn")]
    public string? TargetEndpointArn { get; init; }

    /// <summary>
    /// The type of the serverless replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationType")]
    public ReplicationType? ReplicationType { get; init; }

    /// <summary>
    /// The current status of the serverless replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionData")]
    public ProvisionData? ProvisionData { get; init; }

    /// <summary>
    /// The status output of premigration assessment in describe-replications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PremigrationAssessmentStatuses")]
    public IReadOnlyList<PremigrationAssessmentStatus>? PremigrationAssessmentStatuses { get; init; }

    /// <summary>
    /// The reason the replication task was stopped. This response parameter can return one of the following values: "Stop Reason NORMAL" "Stop Reason RECOVERABLE_ERROR" "Stop Reason FATAL_ERROR" "Stop Reason FULL_LOAD_ONLY_FINISHED" "Stop Reason STOPPED_AFTER_FULL_LOAD" – Full load completed, with cached changes not applied "Stop Reason STOPPED_AFTER_CACHED_EVENTS" – Full load completed, with cached changes applied "Stop Reason EXPRESS_LICENSE_LIMITS_REACHED" "Stop Reason STOPPED_AFTER_DDL_APPLY" – User-defined stop task after DDL applied "Stop Reason STOPPED_DUE_TO_LOW_MEMORY" "Stop Reason STOPPED_D
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StopReason")]
    public string? StopReason { get; init; }

    /// <summary>
    /// Error and other information about why a serverless replication failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureMessages")]
    public IReadOnlyList<string>? FailureMessages { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationStats")]
    public ReplicationStats? ReplicationStats { get; init; }

    /// <summary>
    /// The type of replication to start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartReplicationType")]
    public string? StartReplicationType { get; init; }

    /// <summary>
    /// Indicates the start time for a change data capture (CDC) operation. Use either CdcStartTime or CdcStartPosition to specify when you want a CDC operation to start. Specifying both values results in an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CdcStartTime")]
    public DateTimeOffset? CdcStartTime { get; init; }

    /// <summary>
    /// Indicates the start time for a change data capture (CDC) operation. Use either CdcStartTime or CdcStartPosition to specify when you want a CDC operation to start. Specifying both values results in an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CdcStartPosition")]
    public string? CdcStartPosition { get; init; }

    /// <summary>
    /// Indicates when you want a change data capture (CDC) operation to stop. The value can be either server time or commit time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CdcStopPosition")]
    public string? CdcStopPosition { get; init; }

    /// <summary>
    /// Indicates the last checkpoint that occurred during a change data capture (CDC) operation. You can provide this value to the CdcStartPosition parameter to start a CDC operation that begins at that checkpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecoveryCheckpoint")]
    public string? RecoveryCheckpoint { get; init; }

    /// <summary>
    /// The time the serverless replication was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationCreateTime")]
    public DateTimeOffset? ReplicationCreateTime { get; init; }

    /// <summary>
    /// The time the serverless replication was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationUpdateTime")]
    public DateTimeOffset? ReplicationUpdateTime { get; init; }

    /// <summary>
    /// The timestamp when replication was last stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationLastStopTime")]
    public DateTimeOffset? ReplicationLastStopTime { get; init; }

    /// <summary>
    /// The timestamp when DMS will deprovision the replication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationDeprovisionTime")]
    public DateTimeOffset? ReplicationDeprovisionTime { get; init; }

    /// <summary>
    /// Indicates whether the serverless replication is read-only. When set to true, this replication is managed by DMS as part of a zero-ETL integration and cannot be modified or deleted directly. You can only modify or delete read-only replications through their associated zero-ETL integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsReadOnly")]
    public bool? IsReadOnly { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Replication? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationConfigIdentifier.ValueEquals(other.ReplicationConfigIdentifier)
            && ReplicationConfigArn.ValueEquals(other.ReplicationConfigArn)
            && SourceEndpointArn.ValueEquals(other.SourceEndpointArn)
            && TargetEndpointArn.ValueEquals(other.TargetEndpointArn)
            && ReplicationType.ValueEquals(other.ReplicationType)
            && Status.ValueEquals(other.Status)
            && ProvisionData.ValueEquals(other.ProvisionData)
            && PremigrationAssessmentStatuses.ValueEquals(other.PremigrationAssessmentStatuses)
            && StopReason.ValueEquals(other.StopReason)
            && FailureMessages.ValueEquals(other.FailureMessages)
            && ReplicationStats.ValueEquals(other.ReplicationStats)
            && StartReplicationType.ValueEquals(other.StartReplicationType)
            && CdcStartTime.ValueEquals(other.CdcStartTime)
            && CdcStartPosition.ValueEquals(other.CdcStartPosition)
            && CdcStopPosition.ValueEquals(other.CdcStopPosition)
            && RecoveryCheckpoint.ValueEquals(other.RecoveryCheckpoint)
            && ReplicationCreateTime.ValueEquals(other.ReplicationCreateTime)
            && ReplicationUpdateTime.ValueEquals(other.ReplicationUpdateTime)
            && ReplicationLastStopTime.ValueEquals(other.ReplicationLastStopTime)
            && ReplicationDeprovisionTime.ValueEquals(other.ReplicationDeprovisionTime)
            && IsReadOnly.ValueEquals(other.IsReadOnly)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationConfigIdentifier);
        hash.AddValue(ReplicationConfigArn);
        hash.AddValue(SourceEndpointArn);
        hash.AddValue(TargetEndpointArn);
        hash.AddValue(ReplicationType);
        hash.AddValue(Status);
        hash.AddValue(ProvisionData);
        hash.AddValue(PremigrationAssessmentStatuses);
        hash.AddValue(StopReason);
        hash.AddValue(FailureMessages);
        hash.AddValue(ReplicationStats);
        hash.AddValue(StartReplicationType);
        hash.AddValue(CdcStartTime);
        hash.AddValue(CdcStartPosition);
        hash.AddValue(CdcStopPosition);
        hash.AddValue(RecoveryCheckpoint);
        hash.AddValue(ReplicationCreateTime);
        hash.AddValue(ReplicationUpdateTime);
        hash.AddValue(ReplicationLastStopTime);
        hash.AddValue(ReplicationDeprovisionTime);
        hash.AddValue(IsReadOnly);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
