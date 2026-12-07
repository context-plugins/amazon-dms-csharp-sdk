using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// Specifies whether the data migration is full-load only, change data capture (CDC) only, or full-load and CDC.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataMigrationTypeDataMigration>))]
public sealed class DataMigrationTypeDataMigration : OpenStringEnum<DataMigrationTypeDataMigration>
{
    private DataMigrationTypeDataMigration(string value) : base(value)
    {
    }

    public static readonly DataMigrationTypeDataMigration FullLoad = new("full-load");

    public static readonly DataMigrationTypeDataMigration Cdc = new("cdc");

    public static readonly DataMigrationTypeDataMigration FullLoadAndCdc = new("full-load-and-cdc");

    public TResult Match<TResult>(Func<TResult> onFullLoad,
        Func<TResult> onCdc,
        Func<TResult> onFullLoadAndCdc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FullLoad => onFullLoad(),
            _ when this == Cdc => onCdc(),
            _ when this == FullLoadAndCdc => onFullLoadAndCdc(),
            _ => otherwise(Value)
        };

    public void Match(Action onFullLoad, Action onCdc, Action onFullLoadAndCdc, Action<string> otherwise)
    {
        if (this == FullLoad) onFullLoad();
        else if (this == Cdc) onCdc();
        else if (this == FullLoadAndCdc) onFullLoadAndCdc();
        else otherwise(Value);
    }
}
