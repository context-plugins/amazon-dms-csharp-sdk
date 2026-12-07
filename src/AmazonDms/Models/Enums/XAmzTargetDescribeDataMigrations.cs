using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDataMigrations>))]
public sealed class XAmzTargetDescribeDataMigrations : OpenStringEnum<XAmzTargetDescribeDataMigrations>
{
    private XAmzTargetDescribeDataMigrations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDataMigrations AmazonDmSv20160101DescribeDataMigrations = new(
        "AmazonDMSv20160101.DescribeDataMigrations");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeDataMigrations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeDataMigrations => onAmazonDmSv20160101DescribeDataMigrations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeDataMigrations, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeDataMigrations) onAmazonDmSv20160101DescribeDataMigrations();
        else otherwise(Value);
    }
}
