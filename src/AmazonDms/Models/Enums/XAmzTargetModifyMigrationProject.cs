using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyMigrationProject>))]
public sealed class XAmzTargetModifyMigrationProject : OpenStringEnum<XAmzTargetModifyMigrationProject>
{
    private XAmzTargetModifyMigrationProject(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyMigrationProject AmazonDmSv20160101ModifyMigrationProject = new(
        "AmazonDMSv20160101.ModifyMigrationProject");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101ModifyMigrationProject,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101ModifyMigrationProject => onAmazonDmSv20160101ModifyMigrationProject(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101ModifyMigrationProject, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101ModifyMigrationProject) onAmazonDmSv20160101ModifyMigrationProject();
        else otherwise(Value);
    }
}
