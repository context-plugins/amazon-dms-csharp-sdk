using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record TableStatistics
{
    /// <summary>
    /// The schema name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SchemaName")]
    public string? SchemaName { get; init; }

    /// <summary>
    /// The name of the table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableName")]
    public string? TableName { get; init; }

    /// <summary>
    /// The number of insert actions performed on a table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Inserts")]
    public int? Inserts { get; init; }

    /// <summary>
    /// The number of delete actions performed on a table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Deletes")]
    public int? Deletes { get; init; }

    /// <summary>
    /// The number of update actions performed on a table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updates")]
    public int? Updates { get; init; }

    /// <summary>
    /// The data definition language (DDL) used to build and modify the structure of your tables.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ddls")]
    public int? Ddls { get; init; }

    /// <summary>
    /// The number of insert actions applied on a target table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppliedInserts")]
    public int? AppliedInserts { get; init; }

    /// <summary>
    /// The number of delete actions applied on a target table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppliedDeletes")]
    public int? AppliedDeletes { get; init; }

    /// <summary>
    /// The number of update actions applied on a target table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppliedUpdates")]
    public int? AppliedUpdates { get; init; }

    /// <summary>
    /// The number of data definition language (DDL) statements used to build and modify the structure of your tables applied on the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppliedDdls")]
    public int? AppliedDdls { get; init; }

    /// <summary>
    /// The number of rows added during the full load operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullLoadRows")]
    public int? FullLoadRows { get; init; }

    /// <summary>
    /// The number of rows that failed conditional checks during the full load operation (valid only for migrations where DynamoDB is the target).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullLoadCondtnlChkFailedRows")]
    public int? FullLoadCondtnlChkFailedRows { get; init; }

    /// <summary>
    /// The number of rows that failed to load during the full load operation (valid only for migrations where DynamoDB is the target).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullLoadErrorRows")]
    public int? FullLoadErrorRows { get; init; }

    /// <summary>
    /// The time when the full load operation started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullLoadStartTime")]
    public DateTimeOffset? FullLoadStartTime { get; init; }

    /// <summary>
    /// The time when the full load operation completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullLoadEndTime")]
    public DateTimeOffset? FullLoadEndTime { get; init; }

    /// <summary>
    /// A value that indicates if the table was reloaded (true) or loaded as part of a new full load operation (false).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullLoadReloaded")]
    public bool? FullLoadReloaded { get; init; }

    /// <summary>
    /// The last time a table was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateTime")]
    public DateTimeOffset? LastUpdateTime { get; init; }

    /// <summary>
    /// The state of the tables described. Valid states: Table does not exist | Before load | Full load | Table completed | Table cancelled | Table error | Table is being reloaded
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableState")]
    public string? TableState { get; init; }

    /// <summary>
    /// The number of records that have yet to be validated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationPendingRecords")]
    public int? ValidationPendingRecords { get; init; }

    /// <summary>
    /// The number of records that failed validation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationFailedRecords")]
    public int? ValidationFailedRecords { get; init; }

    /// <summary>
    /// The number of records that couldn't be validated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationSuspendedRecords")]
    public int? ValidationSuspendedRecords { get; init; }

    /// <summary>
    /// The validation state of the table. This parameter can have the following values: Not enabled – Validation isn't enabled for the table in the migration task. Pending records – Some records in the table are waiting for validation. Mismatched records – Some records in the table don't match between the source and target. Suspended records – Some records in the table couldn't be validated. No primary key –The table couldn't be validated because it has no primary key. Table error – The table wasn't validated because it's in an error state and some data wasn't migrated. Validated – All rows in the ta
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationState")]
    public string? ValidationState { get; init; }

    /// <summary>
    /// Additional details about the state of validation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationStateDetails")]
    public string? ValidationStateDetails { get; init; }

    /// <summary>
    /// Records the current state of table resynchronization in the migration task. This parameter can have the following values: Not enabled – Resync is not enabled for the table in the migration task. Pending – The tables are waiting for resync. In progress – Resync in progress for some records in the table. No primary key – The table could not be resynced because it has no primary key. Last resync at: date/time – Resync session is finished at time. Time provided in UTC format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResyncState")]
    public string? ResyncState { get; init; }

    /// <summary>
    /// Records the total number of mismatched data rows where the system attempted to apply fixes in the target database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResyncRowsAttempted")]
    public int? ResyncRowsAttempted { get; init; }

    /// <summary>
    /// Records the total number of mismatched data rows where fixes were successfully applied in the target database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResyncRowsSucceeded")]
    public int? ResyncRowsSucceeded { get; init; }

    /// <summary>
    /// Records the total number of mismatched data rows where fix attempts failed in the target database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResyncRowsFailed")]
    public int? ResyncRowsFailed { get; init; }

    /// <summary>
    /// Calculates the percentage of failed validations that were successfully resynced to the system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResyncProgress")]
    public double? ResyncProgress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
