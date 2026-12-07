using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Options for reload. Specify data-reload to reload the data and re-validate it if validation is enabled. Specify validate-only to re-validate the table. This option applies only when validation is enabled for the replication.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReloadOptionAwsDatabaseMigrationServiceOperationsApi>))]
public sealed class ReloadOptionAwsDatabaseMigrationServiceOperationsApi : OpenStringEnum<ReloadOptionAwsDatabaseMigrationServiceOperationsApi>
{
    private ReloadOptionAwsDatabaseMigrationServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly ReloadOptionAwsDatabaseMigrationServiceOperationsApi DataReload = new("data-reload");

    public static readonly ReloadOptionAwsDatabaseMigrationServiceOperationsApi ValidateOnly = new("validate-only");

    public TResult Match<TResult>(Func<TResult> onDataReload,
        Func<TResult> onValidateOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataReload => onDataReload(),
            _ when this == ValidateOnly => onValidateOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataReload, Action onValidateOnly, Action<string> otherwise)
    {
        if (this == DataReload) onDataReload();
        else if (this == ValidateOnly) onValidateOnly();
        else otherwise(Value);
    }
}
