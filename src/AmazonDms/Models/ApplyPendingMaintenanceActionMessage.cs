using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Models;

namespace AmazonDms.Models;

public record ApplyPendingMaintenanceActionMessage
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the DMS resource that the pending maintenance action applies to.
    /// </summary>
    [JsonPropertyName("ReplicationInstanceArn")]
    public required string ReplicationInstanceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The pending maintenance action to apply to this resource. Valid values: os-upgrade, system-update, db-upgrade, os-patch
    /// </summary>
    [JsonPropertyName("ApplyAction")]
    public required string ApplyAction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A value that specifies the type of opt-in request, or undoes an opt-in request. You can't undo an opt-in request of type immediate. Valid values: immediate - Apply the maintenance action immediately. next-maintenance - Apply the maintenance action during the next maintenance window for the resource. undo-opt-in - Cancel any existing next-maintenance opt-in requests.
    /// </summary>
    [JsonPropertyName("OptInType")]
    public required string OptInType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
