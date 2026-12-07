using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDatabaseMigrationServiceReplicationApi>))]
public sealed class XAmzTargetAwsDatabaseMigrationServiceReplicationApi : OpenStringEnum<XAmzTargetAwsDatabaseMigrationServiceReplicationApi>
{
    private XAmzTargetAwsDatabaseMigrationServiceReplicationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDatabaseMigrationServiceReplicationApi AmazonDmSv20160101DescribeReplications = new(
        "AmazonDMSv20160101.DescribeReplications");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeReplications,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeReplications => onAmazonDmSv20160101DescribeReplications(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeReplications, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeReplications) onAmazonDmSv20160101DescribeReplications();
        else otherwise(Value);
    }
}
