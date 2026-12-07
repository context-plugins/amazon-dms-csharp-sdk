using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyReplicationConfig>))]
public sealed class XAmzTargetModifyReplicationConfig : OpenStringEnum<XAmzTargetModifyReplicationConfig>
{
    private XAmzTargetModifyReplicationConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyReplicationConfig AmazonDmSv20160101ModifyReplicationConfig = new(
        "AmazonDMSv20160101.ModifyReplicationConfig");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ModifyReplicationConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101ModifyReplicationConfig => onAmazonDmSv20160101ModifyReplicationConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ModifyReplicationConfig, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ModifyReplicationConfig) onAmazonDmSv20160101ModifyReplicationConfig();
        else otherwise(Value);
    }
}
