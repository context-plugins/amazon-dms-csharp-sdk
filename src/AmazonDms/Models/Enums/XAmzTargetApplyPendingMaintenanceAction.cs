using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetApplyPendingMaintenanceAction>))]
public sealed class XAmzTargetApplyPendingMaintenanceAction : OpenStringEnum<XAmzTargetApplyPendingMaintenanceAction>
{
    private XAmzTargetApplyPendingMaintenanceAction(string value) : base(value)
    {
    }

    public static readonly XAmzTargetApplyPendingMaintenanceAction AmazonDmSv20160101ApplyPendingMaintenanceAction = new(
        "AmazonDMSv20160101.ApplyPendingMaintenanceAction");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ApplyPendingMaintenanceAction,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101ApplyPendingMaintenanceAction => onAmazonDmSv20160101ApplyPendingMaintenanceAction(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ApplyPendingMaintenanceAction, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101ApplyPendingMaintenanceAction) onAmazonDmSv20160101ApplyPendingMaintenanceAction();
        else otherwise(Value);
    }
}
