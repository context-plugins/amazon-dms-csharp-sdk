using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteMigrationProject>))]
public sealed class XAmzTargetDeleteMigrationProject : OpenStringEnum<XAmzTargetDeleteMigrationProject>
{
    private XAmzTargetDeleteMigrationProject(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteMigrationProject AmazonDmSv20160101DeleteMigrationProject = new(
        "AmazonDMSv20160101.DeleteMigrationProject");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101DeleteMigrationProject,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101DeleteMigrationProject => onAmazonDmSv20160101DeleteMigrationProject(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101DeleteMigrationProject, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101DeleteMigrationProject) onAmazonDmSv20160101DeleteMigrationProject();
        else otherwise(Value);
    }
}
