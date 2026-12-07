using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePendingMaintenanceActions>))]
public sealed class XAmzTargetDescribePendingMaintenanceActions : OpenStringEnum<XAmzTargetDescribePendingMaintenanceActions>
{
    private XAmzTargetDescribePendingMaintenanceActions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePendingMaintenanceActions AmazonDmSv20160101DescribePendingMaintenanceActions = new(
        "AmazonDMSv20160101.DescribePendingMaintenanceActions");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribePendingMaintenanceActions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribePendingMaintenanceActions => onAmazonDmSv20160101DescribePendingMaintenanceActions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribePendingMaintenanceActions, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribePendingMaintenanceActions) onAmazonDmSv20160101DescribePendingMaintenanceActions();
        else otherwise(Value);
    }
}
