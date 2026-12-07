using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The authentication type for the database connection. Valid values are PASSWORD or NO.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthTypeAwsDatabaseMigrationServiceDataProviderApi>))]
public sealed class AuthTypeAwsDatabaseMigrationServiceDataProviderApi : OpenStringEnum<AuthTypeAwsDatabaseMigrationServiceDataProviderApi>
{
    private AuthTypeAwsDatabaseMigrationServiceDataProviderApi(string value) : base(value)
    {
    }

    public static readonly AuthTypeAwsDatabaseMigrationServiceDataProviderApi No = new("no");

    public static readonly AuthTypeAwsDatabaseMigrationServiceDataProviderApi Password = new("password");

    public TResult Match<TResult>(Func<TResult> onNo, Func<TResult> onPassword, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == No => onNo(),
            _ when this == Password => onPassword(),
            _ => otherwise(Value)
        };

    public void Match(Action onNo, Action onPassword, Action<string> otherwise)
    {
        if (this == No) onNo();
        else if (this == Password) onPassword();
        else otherwise(Value);
    }
}
