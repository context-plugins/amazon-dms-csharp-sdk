using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRebootReplicationInstance>))]
public sealed class XAmzTargetRebootReplicationInstance : OpenStringEnum<XAmzTargetRebootReplicationInstance>
{
    private XAmzTargetRebootReplicationInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRebootReplicationInstance AmazonDmSv20160101RebootReplicationInstance = new(
        "AmazonDMSv20160101.RebootReplicationInstance");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101RebootReplicationInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101RebootReplicationInstance => onAmazonDmSv20160101RebootReplicationInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101RebootReplicationInstance, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101RebootReplicationInstance) onAmazonDmSv20160101RebootReplicationInstance();
        else otherwise(Value);
    }
}
