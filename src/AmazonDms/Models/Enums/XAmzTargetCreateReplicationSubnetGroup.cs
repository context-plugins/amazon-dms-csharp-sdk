using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateReplicationSubnetGroup>))]
public sealed class XAmzTargetCreateReplicationSubnetGroup : OpenStringEnum<XAmzTargetCreateReplicationSubnetGroup>
{
    private XAmzTargetCreateReplicationSubnetGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateReplicationSubnetGroup AmazonDmSv20160101CreateReplicationSubnetGroup = new(
        "AmazonDMSv20160101.CreateReplicationSubnetGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CreateReplicationSubnetGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101CreateReplicationSubnetGroup => onAmazonDmSv20160101CreateReplicationSubnetGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CreateReplicationSubnetGroup, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101CreateReplicationSubnetGroup) onAmazonDmSv20160101CreateReplicationSubnetGroup();
        else otherwise(Value);
    }
}
