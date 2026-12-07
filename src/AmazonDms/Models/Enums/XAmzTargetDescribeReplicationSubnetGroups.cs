using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeReplicationSubnetGroups>))]
public sealed class XAmzTargetDescribeReplicationSubnetGroups : OpenStringEnum<XAmzTargetDescribeReplicationSubnetGroups>
{
    private XAmzTargetDescribeReplicationSubnetGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeReplicationSubnetGroups AmazonDmSv20160101DescribeReplicationSubnetGroups = new(
        "AmazonDMSv20160101.DescribeReplicationSubnetGroups");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeReplicationSubnetGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeReplicationSubnetGroups => onAmazonDmSv20160101DescribeReplicationSubnetGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeReplicationSubnetGroups, Action<string> otherwise)
    {
        if (this ==
            AmazonDmSv20160101DescribeReplicationSubnetGroups) onAmazonDmSv20160101DescribeReplicationSubnetGroups();
        else otherwise(Value);
    }
}
