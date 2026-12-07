using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteReplicationSubnetGroup>))]
public sealed class XAmzTargetDeleteReplicationSubnetGroup : OpenStringEnum<XAmzTargetDeleteReplicationSubnetGroup>
{
    private XAmzTargetDeleteReplicationSubnetGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteReplicationSubnetGroup AmazonDmSv20160101DeleteReplicationSubnetGroup = new(
        "AmazonDMSv20160101.DeleteReplicationSubnetGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteReplicationSubnetGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DeleteReplicationSubnetGroup => onAmazonDmSv20160101DeleteReplicationSubnetGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteReplicationSubnetGroup, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteReplicationSubnetGroup) onAmazonDmSv20160101DeleteReplicationSubnetGroup();
        else otherwise(Value);
    }
}
