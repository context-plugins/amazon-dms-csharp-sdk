using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeInstanceProfiles>))]
public sealed class XAmzTargetDescribeInstanceProfiles : OpenStringEnum<XAmzTargetDescribeInstanceProfiles>
{
    private XAmzTargetDescribeInstanceProfiles(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeInstanceProfiles AmazonDmSv20160101DescribeInstanceProfiles = new(
        "AmazonDMSv20160101.DescribeInstanceProfiles");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeInstanceProfiles,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DescribeInstanceProfiles => onAmazonDmSv20160101DescribeInstanceProfiles(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeInstanceProfiles, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeInstanceProfiles) onAmazonDmSv20160101DescribeInstanceProfiles();
        else otherwise(Value);
    }
}
