using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyReplicationInstance>))]
public sealed class XAmzTargetModifyReplicationInstance : OpenStringEnum<XAmzTargetModifyReplicationInstance>
{
    private XAmzTargetModifyReplicationInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyReplicationInstance AmazonDmSv20160101ModifyReplicationInstance = new(
        "AmazonDMSv20160101.ModifyReplicationInstance");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ModifyReplicationInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101ModifyReplicationInstance => onAmazonDmSv20160101ModifyReplicationInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ModifyReplicationInstance, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ModifyReplicationInstance) onAmazonDmSv20160101ModifyReplicationInstance();
        else otherwise(Value);
    }
}
