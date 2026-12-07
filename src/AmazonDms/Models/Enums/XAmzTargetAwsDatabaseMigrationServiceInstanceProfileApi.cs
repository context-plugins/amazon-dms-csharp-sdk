using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDatabaseMigrationServiceInstanceProfileApi>))]
public sealed class XAmzTargetAwsDatabaseMigrationServiceInstanceProfileApi : OpenStringEnum<XAmzTargetAwsDatabaseMigrationServiceInstanceProfileApi>
{
    private XAmzTargetAwsDatabaseMigrationServiceInstanceProfileApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDatabaseMigrationServiceInstanceProfileApi AmazonDmSv20160101CreateInstanceProfile = new(
        "AmazonDMSv20160101.CreateInstanceProfile");

    public TResult Match<TResult>(Func<TResult> onAmazonDmSv20160101CreateInstanceProfile,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonDmSv20160101CreateInstanceProfile => onAmazonDmSv20160101CreateInstanceProfile(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonDmSv20160101CreateInstanceProfile, Action<string> otherwise)
    {
        if (this == AmazonDmSv20160101CreateInstanceProfile) onAmazonDmSv20160101CreateInstanceProfile();
        else otherwise(Value);
    }
}
