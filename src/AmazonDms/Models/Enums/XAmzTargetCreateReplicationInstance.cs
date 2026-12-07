using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateReplicationInstance>))]
public sealed class XAmzTargetCreateReplicationInstance : OpenStringEnum<XAmzTargetCreateReplicationInstance>
{
    private XAmzTargetCreateReplicationInstance(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateReplicationInstance AmazonDmSv20160101CreateReplicationInstance = new(
        "AmazonDMSv20160101.CreateReplicationInstance");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CreateReplicationInstance,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101CreateReplicationInstance => onAmazonDmSv20160101CreateReplicationInstance(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CreateReplicationInstance, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101CreateReplicationInstance) onAmazonDmSv20160101CreateReplicationInstance();
        else otherwise(Value);
    }
}
