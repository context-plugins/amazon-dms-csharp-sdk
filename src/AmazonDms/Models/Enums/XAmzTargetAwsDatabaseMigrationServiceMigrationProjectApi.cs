using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDatabaseMigrationServiceMigrationProjectApi>))]
public sealed class XAmzTargetAwsDatabaseMigrationServiceMigrationProjectApi : OpenStringEnum<XAmzTargetAwsDatabaseMigrationServiceMigrationProjectApi>
{
    private XAmzTargetAwsDatabaseMigrationServiceMigrationProjectApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDatabaseMigrationServiceMigrationProjectApi AmazonDmSv20160101CreateMigrationProject = new(
        "AmazonDMSv20160101.CreateMigrationProject");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CreateMigrationProject,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101CreateMigrationProject => onAmazonDmSv20160101CreateMigrationProject(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CreateMigrationProject, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101CreateMigrationProject) onAmazonDmSv20160101CreateMigrationProject();
        else otherwise(Value);
    }
}
