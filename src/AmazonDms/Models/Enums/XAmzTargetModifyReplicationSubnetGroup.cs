using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyReplicationSubnetGroup>))]
public sealed class XAmzTargetModifyReplicationSubnetGroup : OpenStringEnum<XAmzTargetModifyReplicationSubnetGroup>
{
    private XAmzTargetModifyReplicationSubnetGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyReplicationSubnetGroup AmazonDmSv20160101ModifyReplicationSubnetGroup = new(
        "AmazonDMSv20160101.ModifyReplicationSubnetGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ModifyReplicationSubnetGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101ModifyReplicationSubnetGroup => onAmazonDmSv20160101ModifyReplicationSubnetGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ModifyReplicationSubnetGroup, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ModifyReplicationSubnetGroup) onAmazonDmSv20160101ModifyReplicationSubnetGroup();
        else otherwise(Value);
    }
}
