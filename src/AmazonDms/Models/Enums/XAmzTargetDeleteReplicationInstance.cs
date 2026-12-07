using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteReplicationInstance>))]
public sealed class XAmzTargetDeleteReplicationInstance : OpenStringEnum<XAmzTargetDeleteReplicationInstance>
{
    private XAmzTargetDeleteReplicationInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteReplicationInstance AmazonDmSv20160101DeleteReplicationInstance = new(
        "AmazonDMSv20160101.DeleteReplicationInstance");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteReplicationInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DeleteReplicationInstance => onAmazonDmSv20160101DeleteReplicationInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteReplicationInstance, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteReplicationInstance) onAmazonDmSv20160101DeleteReplicationInstance();
        else otherwise(Value);
    }
}
