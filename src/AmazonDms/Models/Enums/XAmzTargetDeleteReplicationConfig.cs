using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteReplicationConfig>))]
public sealed class XAmzTargetDeleteReplicationConfig : OpenStringEnum<XAmzTargetDeleteReplicationConfig>
{
    private XAmzTargetDeleteReplicationConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteReplicationConfig AmazonDmSv20160101DeleteReplicationConfig = new(
        "AmazonDMSv20160101.DeleteReplicationConfig");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteReplicationConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DeleteReplicationConfig => onAmazonDmSv20160101DeleteReplicationConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteReplicationConfig, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteReplicationConfig) onAmazonDmSv20160101DeleteReplicationConfig();
        else otherwise(Value);
    }
}
