using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The authentication method for connecting to the data provider. Valid values are DEFAULT, MONGODB_CR, or SCRAM_SHA_1.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthMechanismAwsDatabaseMigrationServiceDataProviderApi>))]
public sealed class AuthMechanismAwsDatabaseMigrationServiceDataProviderApi : OpenStringEnum<AuthMechanismAwsDatabaseMigrationServiceDataProviderApi>
{
    private AuthMechanismAwsDatabaseMigrationServiceDataProviderApi(string value) : base(value)
    {
    }

    public static readonly AuthMechanismAwsDatabaseMigrationServiceDataProviderApi Default = new("default");

    public static readonly AuthMechanismAwsDatabaseMigrationServiceDataProviderApi MongodbCr = new("mongodb_cr");

    public static readonly AuthMechanismAwsDatabaseMigrationServiceDataProviderApi ScramSha1 = new("scram_sha_1");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onMongodbCr,
        Func<TResult> onScramSha1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == MongodbCr => onMongodbCr(),
            _ when this == ScramSha1 => onScramSha1(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onMongodbCr, Action onScramSha1, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == MongodbCr) onMongodbCr();
        else if (this == ScramSha1) onScramSha1();
        else otherwise(Value);
    }
}
