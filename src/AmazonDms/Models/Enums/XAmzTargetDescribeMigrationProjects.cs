using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeMigrationProjects>))]
public sealed class XAmzTargetDescribeMigrationProjects : OpenStringEnum<XAmzTargetDescribeMigrationProjects>
{
    private XAmzTargetDescribeMigrationProjects(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeMigrationProjects AmazonDmSv20160101DescribeMigrationProjects = new(
        "AmazonDMSv20160101.DescribeMigrationProjects");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DescribeMigrationProjects,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonDmSv20160101DescribeMigrationProjects => onAmazonDmSv20160101DescribeMigrationProjects(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DescribeMigrationProjects, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DescribeMigrationProjects) onAmazonDmSv20160101DescribeMigrationProjects();
        else otherwise(Value);
    }
}
