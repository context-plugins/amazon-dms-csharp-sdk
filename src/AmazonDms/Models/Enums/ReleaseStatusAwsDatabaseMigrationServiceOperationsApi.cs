using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The release status of the replication instance version.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReleaseStatusAwsDatabaseMigrationServiceOperationsApi>))]
public sealed class ReleaseStatusAwsDatabaseMigrationServiceOperationsApi : OpenStringEnum<ReleaseStatusAwsDatabaseMigrationServiceOperationsApi>
{
    private ReleaseStatusAwsDatabaseMigrationServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly ReleaseStatusAwsDatabaseMigrationServiceOperationsApi Beta = new("beta");

    public static readonly ReleaseStatusAwsDatabaseMigrationServiceOperationsApi Prod = new("prod");

    public TResult Match<TResult>(Func<TResult> onBeta, Func<TResult> onProd, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Beta => onBeta(),
            _ when this == Prod => onProd(),
            _ => otherwise(Value)
        };

    public void Match(Action onBeta, Action onProd, Action<string> otherwise)
    {
        if (this == Beta) onBeta();
        else if (this == Prod) onProd();
        else otherwise(Value);
    }
}
