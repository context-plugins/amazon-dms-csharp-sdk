using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Specifies where to migrate source tables on the target, either to a single database or multiple databases. Example: targetDbType=MULTIPLE_DATABASES
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetDbTypeGcpMySqlSettings>))]
public sealed class TargetDbTypeGcpMySqlSettings : OpenStringEnum<TargetDbTypeGcpMySqlSettings>
{
    private TargetDbTypeGcpMySqlSettings(string value) : base(value)
    {
    }

    public static readonly TargetDbTypeGcpMySqlSettings SpecificDatabase = new("specific-database");

    public static readonly TargetDbTypeGcpMySqlSettings MultipleDatabases = new("multiple-databases");

    public TResult Match<TResult>(Func<TResult> onSpecificDatabase,
        Func<TResult> onMultipleDatabases,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SpecificDatabase => onSpecificDatabase(),
            _ when this == MultipleDatabases => onMultipleDatabases(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpecificDatabase, Action onMultipleDatabases, Action<string> otherwise)
    {
        if (this == SpecificDatabase) onSpecificDatabase();
        else if (this == MultipleDatabases) onMultipleDatabases();
        else otherwise(Value);
    }
}
